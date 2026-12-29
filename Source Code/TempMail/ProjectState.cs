using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace TempMail
{
    public sealed class GenerationSettings
    {
        public GenerationSettings()
        {
            Count = 1;
            Provider = string.Empty;
        }

        public int Count { get; set; }

        public string Provider { get; set; }

        public bool ClickToCopy { get; set; }
    }

    public sealed class HistoryRecord
    {
        public HistoryRecord()
        {
            Address = string.Empty;
            CreatedAt = string.Empty;
        }

        public string Address { get; set; }

        public bool IsInvalid { get; set; }

        public string CreatedAt { get; set; }

        public override string ToString()
        {
            return IsInvalid ? Address + "（无效）" : Address;
        }
    }

    public sealed class AppState
    {
        public AppState()
        {
            Version = 1;
            Settings = new GenerationSettings();
            CurrentResults = new List<string>();
            History = new List<HistoryRecord>();
        }

        public int Version { get; set; }

        public GenerationSettings Settings { get; set; }

        public List<string> CurrentResults { get; set; }

        public List<HistoryRecord> History { get; set; }
    }

    public sealed class ResultEntry
    {
        public ResultEntry(string address, bool isInvalid)
        {
            Address = address;
            IsInvalid = isInvalid;
        }

        public string Address { get; private set; }

        public bool IsInvalid { get; set; }

        public override string ToString()
        {
            return IsInvalid ? Address + "（无效）" : Address;
        }
    }

    public sealed class StateStore
    {
        private static readonly JavaScriptSerializer Serializer = new JavaScriptSerializer
        {
            MaxJsonLength = 64 * 1024 * 1024
        };

        private StateStore(string filePath, AppState state)
        {
            FilePath = filePath;
            State = state;
        }

        public string FilePath { get; private set; }

        public AppState State { get; private set; }

        public static string DefaultFilePath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data.json"); }
        }

        public static StateStore LoadOrCreateDefault()
        {
            return LoadOrCreate(DefaultFilePath);
        }

        public static StateStore LoadOrCreate(string filePath)
        {
            filePath = Path.GetFullPath(filePath);
            if (!File.Exists(filePath))
            {
                var store = new StateStore(filePath, new AppState());
                store.Save();
                return store;
            }

            return Load(filePath);
        }

        public static StateStore Load(string filePath)
        {
            filePath = Path.GetFullPath(filePath);
            string json;
            try
            {
                json = File.ReadAllText(filePath, Encoding.UTF8);
            }
            catch (IOException)
            {
                throw;
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }

            AppState state;
            try
            {
                state = Serializer.Deserialize<AppState>(json);
            }
            catch (Exception exception) when (
                !(exception is IOException) && !(exception is UnauthorizedAccessException))
            {
                throw new InvalidDataException("数据文件格式无效。", exception);
            }

            if (state == null)
            {
                throw new InvalidDataException("数据文件内容为空。");
            }

            Normalize(state);
            return new StateStore(filePath, state);
        }

        public void Save()
        {
            var json = Serializer.Serialize(State);
            var directory = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var tempPath = FilePath + ".tmp";
            File.WriteAllText(tempPath, json, new UTF8Encoding(false));
            File.Copy(tempPath, FilePath, true);
            File.Delete(tempPath);
        }

        public void SaveAs(string filePath)
        {
            var previousPath = FilePath;
            FilePath = Path.GetFullPath(filePath);
            try
            {
                Save();
            }
            catch
            {
                FilePath = previousPath;
                throw;
            }
        }

        private static void Normalize(AppState state)
        {
            if (state.Settings == null)
            {
                state.Settings = new GenerationSettings();
            }

            if (state.Settings.Provider == null)
            {
                state.Settings.Provider = string.Empty;
            }

            if (state.Settings.Count < 1)
            {
                state.Settings.Count = 1;
            }
            else if (state.Settings.Count > 100)
            {
                state.Settings.Count = 100;
            }

            if (state.CurrentResults == null)
            {
                state.CurrentResults = new List<string>();
            }

            state.CurrentResults.RemoveAll(string.IsNullOrWhiteSpace);

            if (state.History == null)
            {
                state.History = new List<HistoryRecord>();
            }

            state.History.RemoveAll(record => record == null || string.IsNullOrWhiteSpace(record.Address));
            foreach (var record in state.History)
            {
                if (record.CreatedAt == null)
                {
                    record.CreatedAt = string.Empty;
                }
            }

            if (state.Version <= 0)
            {
                state.Version = 1;
            }
        }
    }
}
