namespace VisitorShapes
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
            this.btnAddCircle = new System.Windows.Forms.Button();
            this.btnAddTriangle = new System.Windows.Forms.Button();
            this.btnAddRectangle = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.topPanel = new System.Windows.Forms.Panel();
            this.drawingPanel = new System.Windows.Forms.Panel();
            this.topPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAddCircle
            // 
            this.btnAddCircle.Location = new System.Drawing.Point(73, 12);
            this.btnAddCircle.Name = "btnAddCircle";
            this.btnAddCircle.Size = new System.Drawing.Size(144, 23);
            this.btnAddCircle.TabIndex = 0;
            this.btnAddCircle.Text = "Add Circle";
            this.btnAddCircle.UseVisualStyleBackColor = true;
            this.btnAddCircle.Click += new System.EventHandler(this.btnAddCircle_Click);
            // 
            // btnAddTriangle
            // 
            this.btnAddTriangle.Location = new System.Drawing.Point(373, 12);
            this.btnAddTriangle.Name = "btnAddTriangle";
            this.btnAddTriangle.Size = new System.Drawing.Size(144, 23);
            this.btnAddTriangle.TabIndex = 1;
            this.btnAddTriangle.Text = "Add Triangle";
            this.btnAddTriangle.UseVisualStyleBackColor = true;
            this.btnAddTriangle.Click += new System.EventHandler(this.btnAddTriangle_Click);
            // 
            // btnAddRectangle
            // 
            this.btnAddRectangle.Location = new System.Drawing.Point(223, 12);
            this.btnAddRectangle.Name = "btnAddRectangle";
            this.btnAddRectangle.Size = new System.Drawing.Size(144, 23);
            this.btnAddRectangle.TabIndex = 2;
            this.btnAddRectangle.Text = "Add Rectangle";
            this.btnAddRectangle.UseVisualStyleBackColor = true;
            this.btnAddRectangle.Click += new System.EventHandler(this.btnAddRectangle_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(523, 12);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(144, 23);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "Export to Binary";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // topPanel
            // 
            this.topPanel.Controls.Add(this.btnAddCircle);
            this.topPanel.Controls.Add(this.btnAddRectangle);
            this.topPanel.Controls.Add(this.btnExport);
            this.topPanel.Controls.Add(this.btnAddTriangle);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(778, 60);
            this.topPanel.TabIndex = 4;
            // 
            // drawingPanel
            // 
            this.drawingPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.drawingPanel.Location = new System.Drawing.Point(0, 60);
            this.drawingPanel.Name = "drawingPanel";
            this.drawingPanel.Size = new System.Drawing.Size(778, 417);
            this.drawingPanel.TabIndex = 5;
            this.drawingPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.drawingPanel_Paint);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(778, 477);
            this.Controls.Add(this.drawingPanel);
            this.Controls.Add(this.topPanel);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.topPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAddCircle;
        private System.Windows.Forms.Button btnAddTriangle;
        private System.Windows.Forms.Button btnAddRectangle;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Panel drawingPanel;
    }
}

