using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace WordTrainer
{
    public class JsonWordSaver : ISaveList<List<AbstractWord>>
    {
        private readonly JsonSerializerOptions _options;

        public JsonWordSaver()
        {
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true
            };
        }

        public List<AbstractWord> Load(string path)
        {
            if (File.Exists(path))
            {
                try
                {
                    string json = File.ReadAllText(path);
                    return JsonSerializer.Deserialize<List<AbstractWord>>(json, _options) ?? new List<AbstractWord>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading: {ex.Message}");
                    return new List<AbstractWord>();
                }
            }
            return new List<AbstractWord>();
        }

        public void Save(List<AbstractWord> data, string path)
        {
            try
            {
                string json = JsonSerializer.Serialize(data, _options);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving: {ex.Message}");
            }
        }
    }
}