using Microsoft.Maui.Storage;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace JLCounter.Models
{
    internal class Counter
    {
        public string FileName { get; set; }
        public string Count { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string InitialValue { get; set;  }

        public Counter()
        {
            Name = string.Empty;
            FileName = $"{Name}.counter.txt";
            Date = DateTime.Now;
            InitialValue = "0";
            Count = InitialValue;
        }
        public void Save()
        {
            if(string.IsNullOrWhiteSpace(Name))
            {
                Name = Path.GetRandomFileName();
            }
            FileName = $"{Name}.counter.txt";
            File.WriteAllText(Path.Combine(FileSystem.AppDataDirectory, FileName), Count);
        }

        public void Delete() =>
            File.Delete(Path.Combine(FileSystem.AppDataDirectory, FileName));


        public static Counter Load(string filename)
        {
            filename = Path.Combine(FileSystem.AppDataDirectory, filename);
            if (!File.Exists(filename))
            {
                throw new FileNotFoundException(filename);
            }
            return
                new()
                {
                    FileName = Path.GetFileName(filename),
                    Count = File.ReadAllText(filename),
                    Date = File.GetCreationTime(filename),
                    Name = Path.GetFileNameWithoutExtension(filename).Replace(".counter", "")
                };
        }

        public static IEnumerable<Counter> LoadAll()
        {
            string appDataPath = FileSystem.AppDataDirectory;
            return Directory.EnumerateFiles(appDataPath, "*.counter.txt")
                .Select(filename => Counter.Load(Path.GetFileName(filename)))
                .OrderByDescending(Counter => Counter.Date);
        }
    }
}
