using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JLCounter.Models
{
    internal class AllCounters
    {
        public ObservableCollection<Counter> Counters { get; set; } = new();
        public AllCounters() => LoadNewCounters();

        public void LoadNewCounters()
        {
            Counters.Clear();
            IEnumerable<Counter> counters = Directory
                .EnumerateFiles(FileSystem.AppDataDirectory, "*.counter.txt")
                .Select(filename => new Counter()
                {
                    FileName = Path.GetFileName(filename),
                    Count = File.ReadAllText(filename),
                    Date = File.GetCreationTime(filename),
                    Name = Path.GetFileNameWithoutExtension(filename).Replace(".counter", "")
                })
                .OrderBy(counter => counter.Date);

            foreach (Counter counter in counters)
            {
                Counters.Add(counter);
            }
        }
    }
}
