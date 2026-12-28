namespace Lab6
{
    partial class fMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lbXml = new System.Windows.Forms.Label();
            this.lbJson = new System.Windows.Forms.Label();
            this.tboxXml = new System.Windows.Forms.TextBox();
            this.tboxJson = new System.Windows.Forms.TextBox();
            this.btnToJson = new System.Windows.Forms.Button();
            this.btnToXml = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnSaveXml = new System.Windows.Forms.Button();
            this.btnSaveJson = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lbStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lbXml.Location = new System.Drawing.Point(20, 15);
            this.lbXml.Name = "lbXml";
            this.lbXml.Size = new System.Drawing.Size(370, 22);
            this.lbXml.TabIndex = 0;
            this.lbXml.Text = "XML";
            this.lbJson.Location = new System.Drawing.Point(410, 15);
            this.lbJson.Name = "lbJson";
            this.lbJson.Size = new System.Drawing.Size(370, 22);
            this.lbJson.TabIndex = 1;
            this.lbJson.Text = "JSON";
            this.tboxXml.Location = new System.Drawing.Point(20, 40);
            this.tboxXml.Name = "tboxXml";
            this.tboxXml.Size = new System.Drawing.Size(370, 300);
            this.tboxXml.TabIndex = 2;
            this.tboxXml.Multiline = true;
            this.tboxXml.AcceptsReturn = true;
            this.tboxXml.MaxLength = 0;
            this.tboxXml.WordWrap = false;
            this.tboxXml.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tboxXml.Font = new System.Drawing.Font("Consolas", 10F);
            this.tboxJson.Location = new System.Drawing.Point(410, 40);
            this.tboxJson.Name = "tboxJson";
            this.tboxJson.Size = new System.Drawing.Size(370, 300);
            this.tboxJson.TabIndex = 3;
            this.tboxJson.Multiline = true;
            this.tboxJson.AcceptsReturn = true;
            this.tboxJson.MaxLength = 0;
            this.tboxJson.WordWrap = false;
            this.tboxJson.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tboxJson.Font = new System.Drawing.Font("Consolas", 10F);
            this.btnToJson.Location = new System.Drawing.Point(20, 355);
            this.btnToJson.Name = "btnToJson";
            this.btnToJson.Size = new System.Drawing.Size(370, 36);
            this.btnToJson.TabIndex = 4;
            this.btnToJson.Text = "XML → JSON";
            this.btnToJson.UseVisualStyleBackColor = true;
            this.btnToJson.Click += new System.EventHandler(this.btnToJson_Click);
            this.btnToXml.Location = new System.Drawing.Point(410, 355);
            this.btnToXml.Name = "btnToXml";
            this.btnToXml.Size = new System.Drawing.Size(370, 36);
            this.btnToXml.TabIndex = 5;
            this.btnToXml.Text = "JSON → XML";
            this.btnToXml.UseVisualStyleBackColor = true;
            this.btnToXml.Click += new System.EventHandler(this.btnToXml_Click);
            this.btnOpen.Location = new System.Drawing.Point(20, 405);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(180, 32);
            this.btnOpen.TabIndex = 6;
            this.btnOpen.Text = "Відкрити файл";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            this.btnSaveXml.Location = new System.Drawing.Point(210, 405);
            this.btnSaveXml.Name = "btnSaveXml";
            this.btnSaveXml.Size = new System.Drawing.Size(180, 32);
            this.btnSaveXml.TabIndex = 7;
            this.btnSaveXml.Text = "Зберегти XML";
            this.btnSaveXml.UseVisualStyleBackColor = true;
            this.btnSaveXml.Click += new System.EventHandler(this.btnSaveXml_Click);
            this.btnSaveJson.Location = new System.Drawing.Point(410, 405);
            this.btnSaveJson.Name = "btnSaveJson";
            this.btnSaveJson.Size = new System.Drawing.Size(180, 32);
            this.btnSaveJson.TabIndex = 8;
            this.btnSaveJson.Text = "Зберегти JSON";
            this.btnSaveJson.UseVisualStyleBackColor = true;
            this.btnSaveJson.Click += new System.EventHandler(this.btnSaveJson_Click);
            this.btnClear.Location = new System.Drawing.Point(600, 405);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(180, 32);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.lbStatus.Location = new System.Drawing.Point(20, 450);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(760, 22);
            this.lbStatus.TabIndex = 10;
            this.lbStatus.Text = "Введіть дані або відкрийте файл";
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 485);
            this.Controls.Add(this.lbXml);
            this.Controls.Add(this.lbJson);
            this.Controls.Add(this.tboxXml);
            this.Controls.Add(this.tboxJson);
            this.Controls.Add(this.btnToJson);
            this.Controls.Add(this.btnToXml);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.btnSaveXml);
            this.Controls.Add(this.btnSaveJson);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lbStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "fMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Адаптер XML ↔ JSON";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lbXml;
        private System.Windows.Forms.Label lbJson;
        private System.Windows.Forms.TextBox tboxXml;
        private System.Windows.Forms.TextBox tboxJson;
        private System.Windows.Forms.Button btnToJson;
        private System.Windows.Forms.Button btnToXml;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnSaveXml;
        private System.Windows.Forms.Button btnSaveJson;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lbStatus;
    }
}
