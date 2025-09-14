using System.Security.Cryptography;


namespace Курсовой_проект
{
    public partial class Antivirus : Form
    {

        public Antivirus()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void сканироватьToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        // Режим сканирования системы

        static public List<string> virus_files = new List<string>();
        private void системуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label2.Text = "сканирование системы";
            Controls.Remove(menuStrip1);

            Button scan_button = new Button();
            scan_button.Text = "Скан";
            scan_button.Location = new Point(185, 125);
            Controls.Add(scan_button);
            scan_button.Click += scan_button_click;
            void scan_button_click(object sender, EventArgs e)
            {

                string root = @"C:\Users\79588\Desktop";
                Directory_walk(root);
                if (virus_files.Count != 0)
                {
                    DialogResult rsl = MessageBox.Show("Количество обнаруженных вирусов - " + virus_files.Count + "\n Вы хотите их удалить?", "Внимание!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (rsl == DialogResult.Yes)
                    {
                        for (int i = 0; i < virus_files.Count; i++)
                        {
                            File.Delete(virus_files[i]);
                        }
                    }
                }
                else MessageBox.Show("Вирусов не обнаружено", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                for (int i = 0; i < virus_files.Count; i++)
                    virus_files.RemoveAt(i);
                // рекурсивный проход по поддиректориям 
                static void Directory_walk(string directory)
                {
                    bool directory_is_open = true;
                    bool file_NotInProcess = true;
                link1: try
                    {
                        // Перебор всех файлов в текущем каталоге
                        foreach (string file in Directory.GetFiles(directory))
                        {
                            if (file_NotInProcess)
                            {
                                if (md5_signatures.Contains(get_md5(file)))
                                {
                                    virus_files.Add(file);
                                }
                                else
                                {
                                    file_NotInProcess = true;
                                    continue;
                                }
                            }

                        }

                        foreach (string subDirectory in Directory.GetDirectories(directory))
                        {
                            if (directory_is_open)
                            {
                                Directory_walk(subDirectory);
                            }

                            else
                            {
                                directory_is_open = true;
                                continue;
                            }
                        }

                    }
                    catch (IOException)
                    {
                        file_NotInProcess = false;
                        goto link1;
                    }
                    catch (UnauthorizedAccessException)
                    {
                        directory_is_open = false;
                    }
                }
                Controls.Remove(scan_button);
                Controls.Add(menuStrip1);
                label2.Text = "не установлен";
            }
        }

        // Режим сканирования файла
        private void файлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Controls.Remove(menuStrip1);
            label2.Text = "сканирование файла";

            Label label3 = new Label();
            label3.Size = new Size(40, 15);
            label3.Location = new Point(45, 128);
            Controls.Add(label3);
            label3.Text = "Файл";

            TextBox filename = new TextBox();
            filename.Location = new Point(100, 125);
            Controls.Add(filename);

            Button load_button = new Button();
            load_button.Location = new Point(215, 125);
            load_button.Text = "Загрузить";
            Controls.Add(load_button);

            // загрузка файла для сканирования
            void load_button_click(object sender, EventArgs e)
            {
                OpenFileDialog dialog = new OpenFileDialog();
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    filename.Text = dialog.FileName;
                }
            }
            load_button.Click += load_button_click;

            // сканирование файла
            Button scan_button = new Button();
            scan_button.Location = new Point(270, 80);
            scan_button.Text = "Скан";
            Controls.Add(scan_button);
            void scan_button_click(object sender, EventArgs e)
            {
                if (File.Exists(filename.Text))
                {
                    if (md5_signatures.Contains(get_md5(filename.Text)))
                    {
                        DialogResult rsl = MessageBox.Show("Файл заражен, вы хотите его удалить?", "Внимание!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (rsl == DialogResult.Yes)
                        {
                            File.Delete(filename.Text);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Файл не заражен", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    Controls.Remove(scan_button);
                    Controls.Remove(load_button);
                    Controls.Remove(filename);
                    Controls.Remove(label3);
                    label2.Text = "не установлен";
                    Controls.Add(menuStrip1);
                }
                else MessageBox.Show("Загрузите файл для сканирования", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            scan_button.Click += scan_button_click;
        }

        // Вирусная база
        static public string[] md5_signatures = File.ReadAllLines("C:\\Users\\79588\\Desktop\\КП ТИМП\\Курсовой проект\\virus_base.txt");

        // Функция, возвращающая хеш код файла
        static public string get_md5(string input)
        {
            using (var hash = MD5.Create())
            {
                using (var stream = File.OpenRead(input))
                {
                    var a = hash.ComputeHash(stream);
                    return BitConverter.ToString(a).Replace("-", string.Empty);
                }
            }
        }


        private void Antivirus_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        // Выход из программы
        private void выходToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult rsl = MessageBox.Show("Вы действительно хотите выйти из приложения?", "Внимание!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rsl == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}