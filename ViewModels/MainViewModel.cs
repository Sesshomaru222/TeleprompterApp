using Microsoft.Win32;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using TeleprompterApp.Dialogues;
using TeleprompterApp.Services;

namespace TeleprompterApp
{
    public class MainViewModel : BaseViewModel
    {

        //Add the ability to upload a document and place that in the teleprompter text area.

        private readonly string filepath = "prompt.txt";
        private readonly string settingsPath = "settings.json";

        private Settings settings;
        public Settings Settings
        {
            get => settings;
            set
            {
                settings = value;
                SetProperty(ref settings, value);
            }
        }



        private string textPrompt = "Insert prompt here";
        public string TextPrompt
        {
            get => textPrompt;
            set
            {
                SetProperty(ref textPrompt, value);
                OnPropertyChanged();
                OnPropertyChanged(nameof(WordsCount));
                startCommand.RaiseCanExecuteChanged();
                clearCommand.RaiseCanExecuteChanged();
                saveCommand.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// Can be implemented through code rather than saved to file.
        /// </summary>
        public string DefaultText = "This is a quick tutorial of the Teleprompter App.\n\n\n" +
            "The start button launches the active teleprompter window, where text is shown in large font, and scrolled through automatically...\n\n\n" +
            "Pace is set via the slider bar which is clamped between 0 (No speed) and 100 (quick)...\n\n" +
            "The clear button is used to clear text in this window, allowing for a quick way to start over or move to the next prompt...\n\n\n" +
            "The save button is used to save the file for later use. This program currently only supports 1 save file, but can be extended to use various save files...\n\n\n" +
            "If you don't want the saved file anymore, clicking the \"Delete Saved Prompt\" button will deleted the saved file permanently...\n\n\n" +
            "If it exists, the saved file will be loaded automatically when next the program opens for quickly picking up where you left off...\n\n\n" +
            "The \"Exit\" button simply closes the program properly...\n\n\n" +
            "I hope you enjoy this teleprompter, and if you have any suggestions for future versions or find a bug in the program, let us know! We'd love to hear from you.";

        public int WordsCount
        {
            get => textPrompt.Split(" ").Count();
        }

        //Use this later to add and save preferences
        private double PreferredSpeed = 30;

        //When font size changes, so too must the amount of \n buffers used to pad the text.
        //The bigger the size, the less of those that will be needed
        private int PreferredFontSize = 40;

        private string displayUI = "Normal";
        public string DisplayUI
        {
            get => displayUI;
            set
            {
                SetProperty(ref displayUI, value);
            }
        }


        //Commands
        public RelayCommand exitCommand { get; }
        public RelayCommand saveCommand { get; }
        public RelayCommand startCommand { get; }
        public RelayCommand deleteSaveCommand { get; }
        public RelayCommand clearCommand { get; }
        public RelayCommand uploadCommand { get; }
        

        public MainViewModel()
        {
            Startup();
            exitCommand = new RelayCommand(Exit);
            saveCommand = new RelayCommand(Save, PromptExists);
            startCommand = new RelayCommand(Start, PromptExists);
            deleteSaveCommand = new RelayCommand(DeleteSave, CanDeleteSave);
            clearCommand = new RelayCommand(ClearPrompt, PromptExists);
            uploadCommand = new RelayCommand(UploadFile);
        }

        private void DeleteSave()
        {
            if(MessageBox.Show("This action will delete your saved prompt. It will NOT delete the prompt currently in the textbox. Proceed?", 
                "Caution", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                FileHandler.DeleteSave(filepath);
                deleteSaveCommand.RaiseCanExecuteChanged();
                DisplayUI = "Saved File Deleted";
            }
        }

        private void UploadFile()
        {
            OpenFileDialog d = new OpenFileDialog();
            d.Title = "Open Word Doc";
            d.Filter = "Word Documents (*.docx)|*.docx";
            d.CheckFileExists = true;
            d.Multiselect = false;

            bool? result = d.ShowDialog();
            if (result.HasValue && result == true)
            {
                string path = d.FileName;
                string text = ReadDocument.ReadDocxText(path);
                TextPrompt = text;
            }
            else
                MessageBox.Show($"Result: {(result == null ? "Null results" : "That didn't work")}");
        }

        private bool CanDeleteSave()
            => FileHandler.CheckIfFileExists(filepath);

        private void Start()
        {
            var window = new PromptWindow();
            window.Title = "Prompt";
            window.Speed = Settings.PreferredSpeed;
            window.PrompterText.FontSize = PreferredFontSize;
            

            //Add buffer spacing then the prompt
            window.PrompterText.Text = "\n\n\n\n\n\n\n\n\n\n" + textPrompt;
            window.ShowDialog();
            
        }

        

        private void Save()
        {
            FileHandler.SaveFile(filepath,textPrompt);
            deleteSaveCommand.RaiseCanExecuteChanged();
            DisplayUI = "Saved";
        }

        private void ClearPrompt()
        {
            TextPrompt = string.Empty;
            saveCommand.RaiseCanExecuteChanged();
            startCommand.RaiseCanExecuteChanged();
            clearCommand.RaiseCanExecuteChanged();
            DisplayUI = "Prompt Cleared";
        }

        private bool PromptExists()
            => !string.IsNullOrWhiteSpace(TextPrompt);

        private void Startup()
        {
            OnStartup();
        }

        private void OnStartup()
        {
            if (FileHandler.CheckIfFileExists(filepath))
            {
                textPrompt = FileHandler.LoadFile(filepath);
            }

            //Load and set settings
            Settings = SettingsManager.LoadSettings(settingsPath);
        }

        private void OnExit()
        {
            SettingsManager.SaveSettings(settingsPath, Settings);
        }

        private void Exit()
        {
            OnExit();
            Application.Current.Shutdown();
        }

        

        private void SetProperty<T>(ref T property, T value, [CallerMemberName] string propertyName = null)
        {
            property = value;
            OnPropertyChanged(propertyName);
        }

        
    }
}
