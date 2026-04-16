namespace Migrar_Datos_Act_baseSQL
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvJson = new DataGridView();
            dgvXml = new DataGridView();
            dgvTxt = new DataGridView();
            dgvCsv = new DataGridView();
            dgvCombinado = new DataGridView();
            btnAgregarJson = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvJson).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvXml).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCsv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCombinado).BeginInit();
            SuspendLayout();
            // 
            // dgvJson
            // 
            dgvJson.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvJson.Location = new Point(897, 198);
            dgvJson.Name = "dgvJson";
            dgvJson.Size = new Size(351, 189);
            dgvJson.TabIndex = 0;
            // 
            // dgvXml
            // 
            dgvXml.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvXml.Location = new Point(554, 12);
            dgvXml.Name = "dgvXml";
            dgvXml.Size = new Size(337, 180);
            dgvXml.TabIndex = 1;
            // 
            // dgvTxt
            // 
            dgvTxt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTxt.Location = new Point(897, 12);
            dgvTxt.Name = "dgvTxt";
            dgvTxt.Size = new Size(351, 180);
            dgvTxt.TabIndex = 2;
            // 
            // dgvCsv
            // 
            dgvCsv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCsv.Location = new Point(554, 198);
            dgvCsv.Name = "dgvCsv";
            dgvCsv.Size = new Size(337, 189);
            dgvCsv.TabIndex = 3;
            // 
            // dgvCombinado
            // 
            dgvCombinado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCombinado.Location = new Point(723, 393);
            dgvCombinado.Name = "dgvCombinado";
            dgvCombinado.Size = new Size(351, 188);
            dgvCombinado.TabIndex = 4;
            // 
            // btnAgregarJson
            // 
            btnAgregarJson.Location = new Point(12, 12);
            btnAgregarJson.Name = "btnAgregarJson";
            btnAgregarJson.Size = new Size(94, 44);
            btnAgregarJson.TabIndex = 5;
            btnAgregarJson.Text = "Agregar Json";
            btnAgregarJson.UseVisualStyleBackColor = true;
            btnAgregarJson.Click += btnAgregarJson_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 642);
            Controls.Add(btnAgregarJson);
            Controls.Add(dgvCombinado);
            Controls.Add(dgvCsv);
            Controls.Add(dgvTxt);
            Controls.Add(dgvXml);
            Controls.Add(dgvJson);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvJson).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvXml).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCsv).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCombinado).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvJson;
        private DataGridView dgvXml;
        private DataGridView dgvTxt;
        private DataGridView dgvCsv;
        private DataGridView dgvCombinado;
        private Button btnAgregarJson;
    }
}