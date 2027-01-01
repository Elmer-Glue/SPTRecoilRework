using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Utils;
using SPTRecoilReworkServerMod.Models;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Path = System.IO.Path;

namespace SPTRecoilReworkLegacyServerMod
{
    [Injectable(InjectionType.Singleton, TypePriority = OnLoadOrder.PostLoad + 1)]
    public class RecoilRework(ISptLogger<RecoilRework> logger, TemplateTable templateTable, JsonUtil jsonUtil, ModHelper modHelper) : IOnLoad
    {
        public Task OnLoadAsync(CancellationToken cancellationToken)
        {
            string modPath = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
            string configPath = Path.Combine(modPath, "config");
            string weaponDataPath = Path.Combine(configPath, "weapondata");
            
            List<string> randomStrings = modHelper.GetJsonDataFromFile<List<string>>(configPath, "strings.json");
            string[] weaponDataJsons = Directory.GetFiles(weaponDataPath, "*.json");
            Dictionary<MongoId, TemplateItem> dbItems = templateTable.Items;
            int configCount = 0;
            
            foreach (string weaponDataJson in weaponDataJsons)
            {
                try
                {
                    configCount += ApplyFile(weaponDataJson, dbItems);
                }
                catch (Exception e)
                {
                    logger.Warning($"Recoil Rework: skipped {Path.GetFileName(weaponDataJson)}: {e.Message}");
                }
            }

            logger.Success($"Successfully loaded Recoil Rework! Loaded custom weapon data for {configCount} weapons. {randomStrings[new Random().Next(0, randomStrings.Count)]}");
            
            return Task.CompletedTask;
        }
        
        private int ApplyFile(string path, Dictionary<MongoId, TemplateItem> dbItems)
        {
            int count = 0;

            foreach (WeaponOverrideConfig overrideConfig in ReadConfigs(path))
            {
                List<string> weaponIds = [.. overrideConfig.WeaponIds ?? []];
                if (overrideConfig.WeaponId != null) weaponIds.Add(overrideConfig.WeaponId);

                foreach (string weaponId in weaponIds)
                {
                    if (!dbItems.TryGetValue(weaponId, out TemplateItem? item))
                    {
                        logger.Warning($"Recoil Rework: unknown weapon id {weaponId} in {Path.GetFileName(path)}");
                        continue;
                    }

                    ApplyOverrides(overrideConfig.OverrideProperties, item);
                    count++;
                }
            }

            return count;
        }

        // a weapondata file holds either one entry or an array of them
        private List<WeaponOverrideConfig> ReadConfigs(string path)
        {
            string json = File.ReadAllText(path);

            if (json.TrimStart().StartsWith('['))
            {
                return jsonUtil.Deserialize<List<WeaponOverrideConfig>>(json) ?? [];
            }

            WeaponOverrideConfig? single = jsonUtil.Deserialize<WeaponOverrideConfig>(json);
            return single == null ? [] : [single];
        }

        // Copy only the keys written in the config. A freshly deserialized TemplateItemProperties has
        // defaults for many other fields (weight, size, stack size...) that must not reach the weapon.
        private void ApplyOverrides(JsonElement overrides, TemplateItem item)
        {
            if (item.Properties is null) return;

            TemplateItemProperties? values = jsonUtil.Deserialize<TemplateItemProperties>(overrides.GetRawText());
            if (values is null) return;

            foreach (JsonProperty entry in overrides.EnumerateObject())
            {
                PropertyInfo? property = typeof(TemplateItemProperties).GetProperties().FirstOrDefault(p =>
                    (p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? p.Name) == entry.Name);

                if (property is null || !property.CanWrite)
                {
                    logger.Warning($"Recoil Rework: unknown property {entry.Name}");
                    continue;
                }

                property.SetValue(item.Properties, property.GetValue(values));
            }
        }
    }
}
