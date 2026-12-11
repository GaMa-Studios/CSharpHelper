using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using EnvDTE;
using Microsoft.VisualStudio.Shell;
using Newtonsoft.Json;

namespace CSharpHelper.UI
{
    public partial class StudyControl : UserControl
    {
        private List<Question> all = new List<Question>();
        private List<Snippet> snippets = new List<Snippet>();
        private Snippet editingSnippet;
        private readonly string snippetsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "CSharpHelper", "snippets.json");

        public StudyControl()
        {
            InitializeComponent();
            LoadData();
            QuestionList.ItemsSource = all;
            if (all.Count > 0) QuestionList.SelectedIndex = 0;
            LoadSnippets();
            BuildSnippetCategories();
        }

        private void LoadData()
        {
            var asm = typeof(StudyControl).Assembly;
            var name = asm.GetManifestResourceNames().FirstOrDefault(x => x.EndsWith("questions.json"));
            if (name == null) return;
            using (var stream = asm.GetManifestResourceStream(name))
            using (var reader = new StreamReader(stream))
                all = JsonConvert.DeserializeObject<List<Question>>(reader.ReadToEnd()) ?? new List<Question>();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) { ApplyFilter(); }
        private void SectionBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (SearchBox == null || SectionBox == null || QuestionList == null) return;
            var query = (SearchBox.Text ?? "").Trim();
            int section = SectionBox.SelectedIndex;
            var result = all.Where(x =>
            {
                bool inSection = section == 0 ||
                    (section == 1 && x.Number >= 1 && x.Number <= 10) ||
                    (section == 2 && x.Number >= 11 && x.Number <= 20) ||
                    (section == 3 && x.Number >= 21 && x.Number <= 30) ||
                    (section == 4 && x.Number >= 31 && x.Number <= 40) ||
                    (section == 5 && x.Number >= 41 && x.Number <= 51);
                bool matches = String.IsNullOrEmpty(query) ||
                    (x.Number + " " + x.Title + " " + x.Answer).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
                return inSection && matches;
            }).ToList();
            QuestionList.ItemsSource = result;
            if (result.Count > 0) QuestionList.SelectedIndex = 0;
            else { AnswerTitle.Text = "Ничего не найдено"; AnswerText.Text = ""; }
        }

        private void QuestionList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var question = QuestionList.SelectedItem as Question;
            if (question == null) return;
            AnswerTitle.Text = question.DisplayTitle;
            AnswerText.Text = question.Answer;
        }

        private void CopyAnswer_Click(object sender, RoutedEventArgs e)
        {
            if (!String.IsNullOrEmpty(AnswerText.Text)) Clipboard.SetText(AnswerText.Text);
        }

        private void LoadSnippets()
        {
            snippets = BuiltInSnippets();
            try
            {
                if (File.Exists(snippetsPath))
                {
                    var custom = JsonConvert.DeserializeObject<List<Snippet>>(File.ReadAllText(snippetsPath));
                    if (custom != null) snippets.AddRange(custom.Where(x => x != null && !String.IsNullOrWhiteSpace(x.Name) && x.Code != null));
                }
            }
            catch (Exception ex)
            {
                TemplateStatus.Text = "Не удалось прочитать пользовательские шаблоны: " + ex.Message;
            }
        }

        private List<Snippet> BuiltInSnippets()
        {
            return new List<Snippet>
            {
                new Snippet("if / else", "Управление потоком", "if (condition)\n{\n    \n}\nelse\n{\n    \n}", false),
                new Snippet("for", "Управление потоком", "for (int i = 0; i < length; i++)\n{\n    \n}", false),
                new Snippet("foreach", "Управление потоком", "foreach (var item in collection)\n{\n    \n}", false),
                new Snippet("while", "Управление потоком", "while (condition)\n{\n    \n}", false),
                new Snippet("switch", "Управление потоком", "switch (value)\n{\n    case 1:\n        break;\n    default:\n        break;\n}", false),
                new Snippet("class", "Типы и ООП", "public class MyClass\n{\n    \n}", false),
                new Snippet("struct", "Типы и ООП", "public struct MyStruct\n{\n    \n}", false),
                new Snippet("interface", "Типы и ООП", "public interface IMyInterface\n{\n    void Execute();\n}", false),
                new Snippet("property", "Типы и ООП", "public string Name { get; set; }", false),
                new Snippet("constructor", "Типы и ООП", "public MyClass()\n{\n    \n}", false),
                new Snippet("List<T>", "Коллекции и LINQ", "var items = new List<string>();", false),
                new Snippet("LINQ Where", "Коллекции и LINQ", "var result = collection.Where(item => /* condition */);", false),
                new Snippet("try / catch", "Обработка ошибок", "try\n{\n    \n}\ncatch (Exception ex)\n{\n    Console.WriteLine(ex.Message);\n}", false),
                new Snippet("TryParse", "Обработка ошибок", "if (int.TryParse(input, out int value))\n{\n    \n}", false),
                new Snippet("Console input", "Ввод-вывод", "string input = Console.ReadLine();\nConsole.WriteLine(input);", false)
            };
        }

        private void BuildSnippetCategories()
        {
            var categories = new List<string> { "Все категории" };
            categories.AddRange(snippets.Select(x => x.Category).Distinct().OrderBy(x => x).ToList());
            SnippetCategoryBox.ItemsSource = categories;
            SnippetCategoryBox.SelectedIndex = 0;
            RefreshSnippetList();
        }

        private void SnippetCategoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) RefreshSnippetList();
        }

        private void RefreshSnippetList()
        {
            if (SnippetCategoryBox == null || SnippetBox == null) return;
            string category = SnippetCategoryBox.SelectedItem as string;
            var items = snippets.Where(x => category == "Все категории" || x.Category == category)
                .OrderBy(x => x.Name).ToList();
            SnippetBox.ItemsSource = items;
            if (items.Count > 0) SnippetBox.SelectedIndex = 0;
            else SnippetPreview.Text = "";
        }

        private void SnippetBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var item = SnippetBox.SelectedItem as Snippet;
            SnippetPreview.Text = item == null ? "" : item.Code;
        }

        private void AddCustomSnippet_Click(object sender, RoutedEventArgs e)
        {
            string name = (CustomNameBox.Text ?? "").Trim();
            string code = CustomCodeBox.Text ?? "";
            var categoryItem = CustomCategoryBox.SelectedItem as ComboBoxItem;
            string category = categoryItem == null ? "Другое" : categoryItem.Content.ToString();
            if (name.Length == 0 || code.Trim().Length == 0)
            {
                MessageBox.Show("Укажи название и текст шаблона.", "C# Developer Helper");
                return;
            }
            if (editingSnippet != null)
            {
                string oldName = editingSnippet.Name;
                string oldCategory = editingSnippet.Category;
                string oldCode = editingSnippet.Code;
                editingSnippet.Name = name;
                editingSnippet.Category = category;
                editingSnippet.Code = code;
                if (!SaveCustomSnippets())
                {
                    editingSnippet.Name = oldName;
                    editingSnippet.Category = oldCategory;
                    editingSnippet.Code = oldCode;
                    return;
                }
                editingSnippet = null;
                SaveCustomButton.Content = "Добавить шаблон";
                BuildSnippetCategories();
                SnippetCategoryBox.SelectedItem = category;
                TemplateStatus.Text = "Изменения сохранены.";
            }
            else
            {
                if (snippets.Any(x => String.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("Шаблон с таким названием уже существует. Выбери другое название.", "C# Developer Helper");
                    return;
                }
                var added = new Snippet(name, category, code, true);
                snippets.Add(added);
                if (!SaveCustomSnippets())
                {
                    snippets.Remove(added);
                    return;
                }
                BuildSnippetCategories();
                SnippetCategoryBox.SelectedItem = category;
                TemplateStatus.Text = "Шаблон сохранён.";
            }
            CustomNameBox.Clear();
            CustomCodeBox.Clear();
        }

        private void EditCustomSnippet_Click(object sender, RoutedEventArgs e)
        {
            var selected = SelectedSnippet;
            if (selected == null || !selected.IsCustom)
            {
                TemplateStatus.Text = "Для изменения выбери пользовательский шаблон.";
                return;
            }
            editingSnippet = selected;
            CustomNameBox.Text = selected.Name;
            CustomCodeBox.Text = selected.Code;
            foreach (ComboBoxItem item in CustomCategoryBox.Items)
                if (String.Equals(Convert.ToString(item.Content), selected.Category, StringComparison.Ordinal))
                    CustomCategoryBox.SelectedItem = item;
            SaveCustomButton.Content = "Сохранить изменения";
            TemplateStatus.Text = "Режим редактирования: измени поля и нажми «Сохранить изменения».";
        }

        private void CancelEditSnippet_Click(object sender, RoutedEventArgs e)
        {
            editingSnippet = null;
            CustomNameBox.Clear();
            CustomCodeBox.Clear();
            SaveCustomButton.Content = "Добавить шаблон";
            TemplateStatus.Text = "Редактирование отменено.";
        }

        private void DeleteCustomSnippet_Click(object sender, RoutedEventArgs e)
        {
            var selected = SnippetBox.SelectedItem as Snippet;
            if (selected == null || !selected.IsCustom)
            {
                TemplateStatus.Text = "Выбери пользовательский шаблон. Встроенные шаблоны удалить нельзя.";
                return;
            }
            int oldIndex = snippets.IndexOf(selected);
            snippets.Remove(selected);
            if (SaveCustomSnippets())
            {
                if (editingSnippet == selected) CancelEditSnippet_Click(null, null);
                BuildSnippetCategories();
                TemplateStatus.Text = "Пользовательский шаблон удалён.";
            }
            else
            {
                snippets.Insert(Math.Max(0, oldIndex), selected);
            }
        }

        private bool SaveCustomSnippets()
        {
            try
            {
                string directory = Path.GetDirectoryName(snippetsPath);
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
                File.WriteAllText(snippetsPath, JsonConvert.SerializeObject(
                    snippets.Where(x => x.IsCustom).ToList(), Formatting.Indented));
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить шаблоны: " + ex.Message, "C# Developer Helper");
                return false;
            }
        }

        private Snippet SelectedSnippet { get { return SnippetBox.SelectedItem as Snippet; } }

        private void CopySnippet_Click(object sender, RoutedEventArgs e)
        {
            var item = SelectedSnippet;
            if (item != null) Clipboard.SetText(item.Code);
        }

        private void InsertSnippet_Click(object sender, RoutedEventArgs e)
        {
            var item = SelectedSnippet;
            if (item == null) return;
            ThreadHelper.ThrowIfNotOnUIThread();
            var dte = Package.GetGlobalService(typeof(DTE)) as DTE;
            var selection = dte == null || dte.ActiveDocument == null ? null : dte.ActiveDocument.Selection as TextSelection;
            if (selection != null) selection.Insert(item.Code);
            else MessageBox.Show("Открой файл с кодом и поставь курсор в место вставки.", "C# Developer Helper");
        }

        private class Question
        {
            public int Number { get; set; }
            public string Title { get; set; }
            public string Answer { get; set; }
            [JsonIgnore] public string DisplayTitle { get { return Number.ToString("00") + ". " + Title; } }
        }

        private class Snippet
        {
            public string Name { get; set; }
            public string Category { get; set; }
            public string Code { get; set; }
            public bool IsCustom { get; set; }
            public Snippet() { }
            public Snippet(string name, string category, string code, bool custom)
            {
                Name = name; Category = category; Code = code; IsCustom = custom;
            }
        }
    }
}