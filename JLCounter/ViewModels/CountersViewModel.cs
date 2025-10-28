using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using JLCounter.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static JLCounter.ViewModels.CounterViewModels;

namespace JLCounter.ViewModels
{
    internal class CountersViewModel
    {
        public ObservableCollection<CounterViewModels> AllCounters { get; }
        public ICommand NewCounter { get; }
        public ICommand SelectCounterCommand { get; }

        public CountersViewModel()
        {
            AllCounters = new ObservableCollection<CounterViewModels>(Models.Counter.LoadAll().Select(n => new CounterViewModels(n)));
            NewCounter = new AsyncRelayCommand<CounterViewModels>(NewCounterAsync);
            SelectCounterCommand = new AsyncRelayCommand<CounterViewModels>(SelectCounterAsync);

            WeakReferenceMessenger.Default.Register<FileDeletedMessage>(this, (recipient, message) =>
            {
                string counterId = message.Value;
                CounterViewModels matchedCounter = AllCounters.Where(n => n.Identifier == counterId).FirstOrDefault();
                if (matchedCounter != null)
                {
                    AllCounters.Remove(matchedCounter);
                }
            });
            WeakReferenceMessenger.Default.Register<FileSavedMessage>(this, (recipient, message) =>
            {
                string oldId = message.OldFileName;
                string newId = message.NewFileName;

                CounterViewModels matchedByNew = AllCounters.Where(n => n.Identifier == newId).FirstOrDefault();
                if (matchedByNew != null)
                {
                    matchedByNew.Reload();
                    AllCounters.Move(AllCounters.IndexOf(matchedByNew), 0);
                    return;
                }

                CounterViewModels matchedByOld = AllCounters.Where(n => n.Identifier == oldId).FirstOrDefault();
                if (matchedByOld != null)
                {
                    int idx = AllCounters.IndexOf(matchedByOld);
                    AllCounters.RemoveAt(idx);
                    AllCounters.Insert(0, new CounterViewModels(Counter.Load(newId)));
                    return;
                }

                // w przeciwnym razie wstaw nowy na początek
                AllCounters.Insert(0, new CounterViewModels(Counter.Load(newId)));
            });
        }

        private async Task NewCounterAsync(CounterViewModels counter)
        {
            await Shell.Current.GoToAsync($"{nameof(Views.CounterPage)}?isEditing=true");
        }

        private async Task SelectCounterAsync(CounterViewModels counter)
        {
            if (counter != null)
            {
                await Shell.Current.GoToAsync($"{nameof(Views.CounterPage)}?load={counter.Identifier}&isEditing=false");
            }
        }
    }
}
