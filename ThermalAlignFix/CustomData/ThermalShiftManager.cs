using GTFO.API.Utilities;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text.Json;
using ThermalAlignFix.Dependencies;
using ThermalAlignFix.Json;

namespace ThermalAlignFix.CustomData
{
    public sealed class ThermalShiftManager
    {
        public static readonly ThermalShiftManager Current;

        private readonly Dictionary<string, List<ThermalShiftData>> _fileToData = new();
        private readonly Dictionary<string, ThermalShiftData> _modelToData = new();

        private void FileChanged(LiveEditEventArgs e)
        {
            DinoLogger.Warning($"LiveEdit File Changed: {e.FileName}");
            LiveEdit.TryReadFileContent(e.FullPath, (content) =>
            {
                ReadFileContent(e.FullPath, content);
            });
        }

        private void FileDeleted(LiveEditEventArgs e)
        {
            DinoLogger.Warning($"LiveEdit File Removed: {e.FileName}");

            RemoveFile(e.FullPath);
        }

        private void FileCreated(LiveEditEventArgs e)
        {
            DinoLogger.Warning($"LiveEdit File Created: {e.FileName}");
            LiveEdit.TryReadFileContent(e.FullPath, (content) =>
            {
                ReadFileContent(e.FullPath, content);
            });
        }

        private void ReadFileContent(string file, string content)
        {
            RemoveFile(file);

            List<ThermalShiftData>? dataList = null;
            try
            {
                dataList = JSON.Deserialize<List<ThermalShiftData>>(content);
            }
            catch (JsonException ex)
            {
                DinoLogger.Error("Error parsing settings json " + file);
                DinoLogger.Error(ex.Message);
            }

            if (dataList == null) return;

            AddFile(file, dataList);
        }

        private void RemoveFile(string file)
        {
            if (!_fileToData.Remove(file, out var list)) return;

            foreach (var item in list)
                _modelToData.Remove(item.Model);
        }

        public void AddFile(string file, List<ThermalShiftData> list)
        {
            if (!_fileToData.TryAdd(file, list)) return;

            foreach (var item in list)
                _modelToData.Add(item.Model, item);
        }

        private ThermalShiftManager()
        {
            if (!MTFOWrapper.HasCustomContent)
            {
                DinoLogger.Log($"No custom path detected! Using vanilla data only.");
                foreach (var item in ThermalShiftData.VanillaData)
                    _modelToData.Add(item.Model, item);
                return;
            }

            string DEFINITION_PATH = Path.Combine(MTFOWrapper.CustomPath, EntryPoint.MODNAME);
            if (!Directory.Exists(DEFINITION_PATH))
            {
                DinoLogger.Log("No directory detected. Creating vanilla data.");
                Directory.CreateDirectory(DEFINITION_PATH);
                var file = File.CreateText(Path.Combine(DEFINITION_PATH, "Vanilla.json"));
                file.WriteLine(JSON.Serialize(ThermalShiftData.VanillaData));
                file.Flush();
                file.Close();
            }
            else
                DinoLogger.Log("Directory detected.");

            foreach (string confFile in Directory.EnumerateFiles(DEFINITION_PATH, "*.json", SearchOption.AllDirectories))
            {
                string content = File.ReadAllText(confFile);
                ReadFileContent(confFile, content);
            }

            var liveEditListener = LiveEdit.CreateListener(DEFINITION_PATH, "*.json", true);
            liveEditListener.FileCreated += FileCreated;
            liveEditListener.FileChanged += FileChanged;
            liveEditListener.FileDeleted += FileDeleted;
        }

        static ThermalShiftManager() => Current = new();

        internal static void Init()
        {

        }

        public static bool TryGetData(string model, [MaybeNullWhen(false)] out ThermalShiftData data) => Current._modelToData.TryGetValue(model, out data);
    }
}
