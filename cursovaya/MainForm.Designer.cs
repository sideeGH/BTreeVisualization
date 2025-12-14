namespace cursovaya
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.text = new System.Windows.Forms.TextBox();
            this.drawpanel = new System.Windows.Forms.Panel();
            this.label = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.OpenLog1 = new System.Windows.Forms.ToolStripButton();
            this.AddWithFile1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.AddElement1 = new System.Windows.Forms.ToolStripButton();
            this.SearchElement1 = new System.Windows.Forms.ToolStripButton();
            this.DeleteVar1 = new System.Windows.Forms.ToolStripSplitButton();
            this.DeleteElement1 = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteTree1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripButton6 = new System.Windows.Forms.ToolStripSeparator();
            this.TreeRank1 = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.File = new System.Windows.Forms.ToolStripMenuItem();
            this.AddWithFile = new System.Windows.Forms.ToolStripMenuItem();
            this.OpenLog = new System.Windows.Forms.ToolStripMenuItem();
            this.Pravka = new System.Windows.Forms.ToolStripMenuItem();
            this.AddElement = new System.Windows.Forms.ToolStripMenuItem();
            this.SearchElement = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteVar = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteElement = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteTree = new System.Windows.Forms.ToolStripMenuItem();
            this.TreeRank = new System.Windows.Forms.ToolStripMenuItem();
            this.About = new System.Windows.Forms.ToolStripMenuItem();
            this.StartButton = new System.Windows.Forms.Button();
            this.toolStrip2.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // text
            // 
            this.text.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.text.Location = new System.Drawing.Point(188, 617);
            this.text.Name = "text";
            this.text.Size = new System.Drawing.Size(122, 20);
            this.text.TabIndex = 0;
            this.text.Visible = false;
            this.text.KeyDown += new System.Windows.Forms.KeyEventHandler(this.text_KeyDown);
            // 
            // drawpanel
            // 
            this.drawpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.drawpanel.Location = new System.Drawing.Point(0, 0);
            this.drawpanel.Name = "drawpanel";
            this.drawpanel.Size = new System.Drawing.Size(1106, 646);
            this.drawpanel.TabIndex = 1;
            this.drawpanel.Paint += new System.Windows.Forms.PaintEventHandler(this.drawpanel_Paint);
            // 
            // label
            // 
            this.label.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label.Location = new System.Drawing.Point(8, 618);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(158, 16);
            this.label.TabIndex = 3;
            this.label.Text = "Выберите операцию\r\n";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(426, 618);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "label2";
            this.label2.Visible = false;
            // 
            // timer1
            // 
            this.timer1.Interval = 3000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Interval = 3000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // toolStrip2
            // 
            this.toolStrip2.BackColor = System.Drawing.SystemColors.Control;
            this.toolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.toolStrip2.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.OpenLog1,
            this.AddWithFile1,
            this.toolStripSeparator1,
            this.AddElement1,
            this.SearchElement1,
            this.DeleteVar1,
            this.toolStripButton6,
            this.TreeRank1});
            this.toolStrip2.Location = new System.Drawing.Point(9, 34);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Size = new System.Drawing.Size(195, 31);
            this.toolStrip2.TabIndex = 2;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // OpenLog1
            // 
            this.OpenLog1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.OpenLog1.Image = global::cursovaya.Properties.Resources.open_file;
            this.OpenLog1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.OpenLog1.Name = "OpenLog1";
            this.OpenLog1.Size = new System.Drawing.Size(28, 28);
            this.OpenLog1.Text = "Открыть результат работы";
            this.OpenLog1.Click += new System.EventHandler(this.OpenLog_Click);
            // 
            // AddWithFile1
            // 
            this.AddWithFile1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.AddWithFile1.Image = global::cursovaya.Properties.Resources.new_file;
            this.AddWithFile1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.AddWithFile1.Name = "AddWithFile1";
            this.AddWithFile1.Size = new System.Drawing.Size(28, 28);
            this.AddWithFile1.Text = "Загрузить элементы с файла";
            this.AddWithFile1.Click += new System.EventHandler(this.AddWithFile_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 31);
            // 
            // AddElement1
            // 
            this.AddElement1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.AddElement1.Image = global::cursovaya.Properties.Resources.arrow;
            this.AddElement1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.AddElement1.Name = "AddElement1";
            this.AddElement1.Size = new System.Drawing.Size(28, 28);
            this.AddElement1.Text = "Вставка";
            this.AddElement1.Click += new System.EventHandler(this.AddElement_Click);
            // 
            // SearchElement1
            // 
            this.SearchElement1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.SearchElement1.Image = global::cursovaya.Properties.Resources.search_interface_symbol;
            this.SearchElement1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.SearchElement1.Name = "SearchElement1";
            this.SearchElement1.Size = new System.Drawing.Size(28, 28);
            this.SearchElement1.Text = "Поиск";
            this.SearchElement1.Click += new System.EventHandler(this.SearchElement_Click);
            // 
            // DeleteVar1
            // 
            this.DeleteVar1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.DeleteVar1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DeleteElement1,
            this.DeleteTree1});
            this.DeleteVar1.Image = global::cursovaya.Properties.Resources.delete__1_;
            this.DeleteVar1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.DeleteVar1.Name = "DeleteVar1";
            this.DeleteVar1.Size = new System.Drawing.Size(40, 28);
            this.DeleteVar1.Text = "Удаление";
            this.DeleteVar1.ButtonClick += new System.EventHandler(this.DeleteElement_Click);
            // 
            // DeleteElement1
            // 
            this.DeleteElement1.Name = "DeleteElement1";
            this.DeleteElement1.Size = new System.Drawing.Size(181, 22);
            this.DeleteElement1.Text = "Удаление элемента";
            this.DeleteElement1.Click += new System.EventHandler(this.DeleteElement_Click);
            // 
            // DeleteTree1
            // 
            this.DeleteTree1.Name = "DeleteTree1";
            this.DeleteTree1.Size = new System.Drawing.Size(181, 22);
            this.DeleteTree1.Text = "Удаление дерева";
            this.DeleteTree1.Click += new System.EventHandler(this.DeleteTree_Click);
            // 
            // toolStripButton6
            // 
            this.toolStripButton6.Name = "toolStripButton6";
            this.toolStripButton6.Size = new System.Drawing.Size(6, 31);
            // 
            // TreeRank1
            // 
            this.TreeRank1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TreeRank1.Image = global::cursovaya.Properties.Resources.resize;
            this.TreeRank1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TreeRank1.Name = "TreeRank1";
            this.TreeRank1.Size = new System.Drawing.Size(28, 28);
            this.TreeRank1.Text = "Указать степень дерева";
            this.TreeRank1.Click += new System.EventHandler(this.TreeRank_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.File,
            this.Pravka,
            this.About});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1106, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // File
            // 
            this.File.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddWithFile,
            this.OpenLog});
            this.File.Name = "File";
            this.File.Size = new System.Drawing.Size(48, 20);
            this.File.Text = "Файл";
            // 
            // AddWithFile
            // 
            this.AddWithFile.Name = "AddWithFile";
            this.AddWithFile.Size = new System.Drawing.Size(233, 22);
            this.AddWithFile.Text = "Загрузить элементы с файла";
            this.AddWithFile.Click += new System.EventHandler(this.AddWithFile_Click);
            // 
            // OpenLog
            // 
            this.OpenLog.Name = "OpenLog";
            this.OpenLog.Size = new System.Drawing.Size(233, 22);
            this.OpenLog.Text = "Открыть результат работы";
            this.OpenLog.Click += new System.EventHandler(this.OpenLog_Click);
            // 
            // Pravka
            // 
            this.Pravka.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddElement,
            this.SearchElement,
            this.DeleteVar,
            this.TreeRank});
            this.Pravka.Name = "Pravka";
            this.Pravka.Size = new System.Drawing.Size(59, 20);
            this.Pravka.Text = "Правка";
            // 
            // AddElement
            // 
            this.AddElement.Name = "AddElement";
            this.AddElement.Size = new System.Drawing.Size(180, 22);
            this.AddElement.Text = "Вставка элемента";
            this.AddElement.Click += new System.EventHandler(this.AddElement_Click);
            // 
            // SearchElement
            // 
            this.SearchElement.Name = "SearchElement";
            this.SearchElement.Size = new System.Drawing.Size(180, 22);
            this.SearchElement.Text = "Поиск элемента";
            this.SearchElement.Click += new System.EventHandler(this.SearchElement_Click);
            // 
            // DeleteVar
            // 
            this.DeleteVar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DeleteElement,
            this.DeleteTree});
            this.DeleteVar.Name = "DeleteVar";
            this.DeleteVar.Size = new System.Drawing.Size(180, 22);
            this.DeleteVar.Text = "Удаление";
            // 
            // DeleteElement
            // 
            this.DeleteElement.Name = "DeleteElement";
            this.DeleteElement.Size = new System.Drawing.Size(180, 22);
            this.DeleteElement.Text = "Элемента";
            this.DeleteElement.Click += new System.EventHandler(this.DeleteElement_Click);
            // 
            // DeleteTree
            // 
            this.DeleteTree.Name = "DeleteTree";
            this.DeleteTree.Size = new System.Drawing.Size(180, 22);
            this.DeleteTree.Text = "Дерева";
            this.DeleteTree.Click += new System.EventHandler(this.DeleteTree_Click);
            // 
            // TreeRank
            // 
            this.TreeRank.Name = "TreeRank";
            this.TreeRank.Size = new System.Drawing.Size(180, 22);
            this.TreeRank.Text = "Степень B-дерева";
            this.TreeRank.Click += new System.EventHandler(this.TreeRank_Click);
            // 
            // About
            // 
            this.About.Name = "About";
            this.About.Size = new System.Drawing.Size(94, 20);
            this.About.Text = "О программе";
            this.About.Click += new System.EventHandler(this.About_Click);
            // 
            // StartButton
            // 
            this.StartButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.StartButton.Location = new System.Drawing.Point(326, 615);
            this.StartButton.Name = "StartButton";
            this.StartButton.Size = new System.Drawing.Size(75, 23);
            this.StartButton.TabIndex = 5;
            this.StartButton.Text = "Выполнить";
            this.StartButton.UseVisualStyleBackColor = true;
            this.StartButton.Visible = false;
            this.StartButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1106, 646);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.StartButton);
            this.Controls.Add(this.toolStrip2);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.text);
            this.Controls.Add(this.label);
            this.Controls.Add(this.drawpanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "В-дерево";
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox text;
        private System.Windows.Forms.Panel drawpanel;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripSplitButton DeleteVar1;
        private System.Windows.Forms.ToolStripButton SearchElement1;
        private System.Windows.Forms.ToolStripButton AddElement1;
        private System.Windows.Forms.ToolStripMenuItem DeleteElement1;
        private System.Windows.Forms.ToolStripMenuItem DeleteTree1;
        private System.Windows.Forms.ToolStripButton OpenLog1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem File;
        private System.Windows.Forms.ToolStripMenuItem AddWithFile;
        private System.Windows.Forms.ToolStripMenuItem Pravka;
        private System.Windows.Forms.ToolStripMenuItem AddElement;
        private System.Windows.Forms.ToolStripMenuItem SearchElement;
        private System.Windows.Forms.ToolStripMenuItem DeleteVar;
        private System.Windows.Forms.ToolStripMenuItem DeleteElement;
        private System.Windows.Forms.ToolStripMenuItem DeleteTree;
        private System.Windows.Forms.ToolStripMenuItem TreeRank;
        private System.Windows.Forms.ToolStripMenuItem About;
        private System.Windows.Forms.ToolStripMenuItem OpenLog;
        private System.Windows.Forms.ToolStripButton AddWithFile1;
        private System.Windows.Forms.ToolStripButton TreeRank1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripButton6;
        private System.Windows.Forms.Button StartButton;
    }
}

