using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Novacode;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

namespace cursovaya
{
    public partial class MainForm : Form
    {
        BTree tree;
        int t = 2;
        string logPath;
        string Mode = null;
        public MainForm()
        {
            tree = new BTree(t);
            InitializeComponent();
            logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BTree_log.docx");
        }

        private void text_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!int.TryParse(text.Text, out int val))
                {
                    MessageBox.Show("Введите число");
                    return;
                }
                e.SuppressKeyPress = true;
                switch(Mode)
                {
                    case "Insert":
                        tree.Insert(val);
                        drawpanel.Refresh();
                        ShowComplexity("Вставка");
                        log("Вставка", val);
                        break;
                    case "Search":
                        bool found = tree.Search(val);
                        drawpanel.Refresh();
                        if (found)
                        {
                            timer2.Stop();
                            timer2.Start();
                            ShowComplexity("Поиск");
                            log("Поиск", val);
                        }
                        else
                            MessageBox.Show($"Элемент {val} не найден");
                            break;
                    case "Delete":
                        tree.Delete(val);
                        drawpanel.Refresh();
                        ShowComplexity("Удаление");
                        log("Удаление", val);
                        break;
                    case "Height":
                        if(val <2)
                        {
                            MessageBox.Show("Степень дерева < 2", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            text.Clear();
                            return;
                        }
                        tree = new BTree(val);
                        drawpanel.Refresh();
                        break;
                }
                text.Clear();
            }
        }

        private void drawpanel_Paint(object sender, PaintEventArgs e)
        {
            if (tree.root == null || tree.root.keys.Count == 0)
                return;
            float panelWidth = drawpanel.Width - 60;
            float panelHeight = drawpanel.Height - 80;
            float treeWidth = tree.MeasureWidth(tree.root);
            float treeHeight = tree.GetTreeHeight(tree.root) * 70;
            float scaleX = treeWidth > panelWidth ? panelWidth / treeWidth : 1.0f;
            float scaleY = treeHeight > panelHeight ? panelHeight / treeHeight : 1.0f;
            float scale = Math.Min(scaleX, scaleY);
            float scaledTreeWidth = treeWidth * scale;
            float scaledTreeHeight = treeHeight * scale;
            float offsetX = (drawpanel.Width - scaledTreeWidth) / 2f;
            float offsetY = (drawpanel.Height - scaledTreeHeight) / 3f;
            e.Graphics.TranslateTransform(offsetX, offsetY);
            e.Graphics.ScaleTransform(scale, scale);
            tree.Draw(e.Graphics, treeWidth / 2, 40);
            e.Graphics.ResetTransform();
        }

        private void AddElement_Click(object sender, EventArgs e)
        {
            Mode = "Insert";
            text.Visible = true;
            StartButton.Visible = true;
            label.Text = "Вставить элемент";
        }

        private void SearchElement_Click(object sender, EventArgs e)
        {
            Mode = "Search";
            text.Visible = true;
            StartButton.Visible = true;
            label.Text = "Найти элемент";
        }

        private void DeleteElement_Click(object sender, EventArgs e)
        {
            Mode = "Delete";
            text.Visible = true;
            StartButton.Visible = true;
            label.Text = "Удалить элемент";
        }

        private void DeleteTree_Click(object sender, EventArgs e)
        {
            tree = new BTree(t);
            drawpanel.Refresh();
            text.Clear();
            StartButton.Visible = false;
            text.Visible = false;
            label.Text = "Выберите операцию";
            ShowComplexity("Удаление");
            log("Удаление");
        }

        private void AddWithFile_Click(object sender, EventArgs e)
        {
            var nums = new List<int>();
            text.Clear();
            text.Visible = false;
            label.Text = "Выберите операцию";
            MessageBox.Show("Файл должен быть в формате .txt по шаблону: \"Число, Число,...\"");
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Выберите файл";
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt";
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string text = System.IO.File.ReadAllText(openFileDialog.FileName);
                    string[] parts = text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    int count = 0;
                    foreach (string p in parts)
                    {
                        string trim = p.Trim();
                        if (int.TryParse(trim, out int val))
                        {
                            tree.Insert(val);
                            count++;
                            nums.Add(val);
                        }
                        else
                            throw new Exception($"Неккоректное значение в файле: \"{trim}\"");
                    }
                    drawpanel.Refresh();
                    MessageBox.Show($"Загружено {count} чисел из файла.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    string el = string.Join(", ", nums) + ".";
                    ShowComplexity("Вставка");
                    log("Вставка", el);
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"Ошибка при чтении файла:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OpenLog_Click(object sender, EventArgs e)
        {
            text.Clear();
            text.Visible = false;
            label.Text = "Выберите операцию";
            StartButton.Visible = false;
            try
            {
                if (System.IO.File.Exists(logPath))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = logPath,
                        UseShellExecute = true
                    });
                }
                else
                    MessageBox.Show("Файл логов ещё не создан или был удалён.", "Нет файла", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при открытии логов:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label2.Visible = false;
            timer1.Stop();
        }
        private void ShowComplexity(string operation)
        {
            label2.Visible = true;
            label2.Text = $"Сложность операции \"{operation}\": O(log n)";
            timer1.Stop();
            timer1.Start();
        }
        private void log(string action, int val)
        {
            try
            {
                string tempImage = Path.Combine(Path.GetTempPath(), $"btree_{Guid.NewGuid():N}.png");
                using (Bitmap bmp = new Bitmap(drawpanel.Width, drawpanel.Height))
                {
                    drawpanel.DrawToBitmap(bmp, new Rectangle(0, 0, drawpanel.Width, drawpanel.Height));
                    using (MemoryStream ms = new MemoryStream())
                    {
                        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        System.IO.File.WriteAllBytes(tempImage, ms.ToArray());
                    }
                }
                DocX doc = System.IO.File.Exists(logPath) ? DocX.Load(logPath) : DocX.Create(logPath);
                var tnr = new Formatting
                {
                    FontFamily = new FontFamily("Times New Roman"),
                    Size = 14d
                };
                var p1 = doc.InsertParagraph("Дата и время: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), false, tnr);
                p1.Alignment = Alignment.left;
                var p2 = doc.InsertParagraph($"{action} элемента {val}", false, tnr);
                    p2.Alignment = Alignment.left;
                    p2.SpacingAfter(5);
                    if (tree.root != null && tree.root.keys.Count > 0 && System.IO.File.Exists(tempImage))
                    {
                        var img = doc.AddImage(tempImage);
                        var picture = img.CreatePicture();
                        double maxWidth = 650;
                        double scale = Math.Min(1.0, maxWidth / picture.Width);
                        picture.Width = (int)(picture.Width * scale);
                        picture.Height = (int)(picture.Height * scale);
                        var p = doc.InsertParagraph();
                        p.AppendPicture(picture);
                        p.Alignment = Alignment.center;
                    }
                doc.InsertParagraph("\n\n", false, tnr);
                doc.Save();
                try { System.IO.File.Delete(tempImage); } catch {}
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при записи лога:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void log(string action)
        {
            try
            {
                DocX doc = System.IO.File.Exists(logPath) ? DocX.Load(logPath) : DocX.Create(logPath);
                var tnr = new Formatting
                {
                    FontFamily = new FontFamily("Times New Roman"),
                    Size = 14d
                };
                var p1 = doc.InsertParagraph("Дата и время: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), false, tnr);
                p1.Alignment = Alignment.left;
                var p2 = doc.InsertParagraph($"{action} всего дерева", false, tnr).SpacingAfter(5).Alignment = Alignment.left;
                doc.InsertParagraph("\n\n", false, tnr);
                doc.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при записи лога:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void log(string action, string el)
        {
            try
            {
                string tempImage = Path.Combine(Path.GetTempPath(), $"btree_{Guid.NewGuid():N}.png");
                using (Bitmap bmp = new Bitmap(drawpanel.Width, drawpanel.Height))
                {
                    drawpanel.DrawToBitmap(bmp, new Rectangle(0, 0, drawpanel.Width, drawpanel.Height));
                    using (MemoryStream ms = new MemoryStream())
                    {
                        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        System.IO.File.WriteAllBytes(tempImage, ms.ToArray());
                    }
                }
                DocX doc = System.IO.File.Exists(logPath) ? DocX.Load(logPath) : DocX.Create(logPath);
                var tnr = new Formatting
                {
                    FontFamily = new FontFamily("Times New Roman"),
                    Size = 14d
                };
                var p1 = doc.InsertParagraph("Дата и время: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), false, tnr);
                p1.Alignment = Alignment.left;
                var p2 = doc.InsertParagraph($"{action} элементов {el}", false, tnr).SpacingAfter(5).Alignment = Alignment.left;
                if (tree.root != null && tree.root.keys.Count > 0 && System.IO.File.Exists(tempImage))
                {
                    var img = doc.AddImage(tempImage);
                    var picture = img.CreatePicture();
                    double maxWidth = 650;
                    double scale = Math.Min(1.0, maxWidth / picture.Width);
                    picture.Width = (int)(picture.Width * scale);
                    picture.Height = (int)(picture.Height * scale);
                    var p = doc.InsertParagraph();
                    p.AppendPicture(picture);
                    p.Alignment = Alignment.center;
                }
                doc.InsertParagraph("\n\n", false, tnr);
                doc.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при записи лога:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            tree.foundKey = null;
            drawpanel.Refresh();
            timer2.Stop();
        }

        private void TreeRank_Click(object sender, EventArgs e)
        {
            MessageBox.Show("При смене минимальной степени B-дерева предыдущее дерево удалится.", "Внимание", MessageBoxButtons.OK,MessageBoxIcon.Warning);
            Mode = "Height";
            text.Visible = true;
            StartButton.Visible = true;
            label.Text = "Степень дерева (≥ 2)";
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            drawpanel.Refresh();
        }

        private void About_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Программа реализует алгоритмы работы B-дерева: вставку, поиск и удаление.\nРазработано на C# с использованием Windows Forms.\nПоддерживается загрузка данных из файла и сохранение отчёта о выполнении операций.", "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(text.Text, out int val))
            {
                MessageBox.Show("Введите число");
                return;
            }
            switch (Mode)
            {
                case "Insert":
                    tree.Insert(val);
                    drawpanel.Refresh();
                    ShowComplexity("Вставка");
                    log("Вставка", val);
                    break;
                case "Search":
                    bool found = tree.Search(val);
                    drawpanel.Refresh();
                    if (found)
                    {
                        timer2.Stop();
                        timer2.Start();
                        ShowComplexity("Поиск");
                        log("Поиск", val);
                    }
                    else
                        MessageBox.Show($"Элемент {val} не найден");
                    break;
                case "Delete":
                    tree.Delete(val);
                    drawpanel.Refresh();
                    ShowComplexity("Удаление");
                    log("Удаление", val);
                    break;
                case "Height":
                    if (val < 2)
                    {
                        MessageBox.Show("Степень дерева < 2", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    tree = new BTree(val);
                    drawpanel.Refresh();
                    break;
            }
            text.Clear();
        }
    }
}