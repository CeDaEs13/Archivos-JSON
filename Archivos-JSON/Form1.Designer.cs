namespace Archivos_JSON
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "Procesamiento de Archivo JSON";

            // label
            this.label1 = new System.Windows.Forms.Label();
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Procesamiento de Archivo JSON";

            // button
            this.btnCargarJSON = new System.Windows.Forms.Button();
            this.btnCargarJSON.Location = new System.Drawing.Point(12, 35);
            this.btnCargarJSON.Name = "btnCargarJSON";
            this.btnCargarJSON.Size = new System.Drawing.Size(120, 23);
            this.btnCargarJSON.TabIndex = 1;
            this.btnCargarJSON.Text = "Cargar JSON";
            this.btnCargarJSON.UseVisualStyleBackColor = true;
            this.btnCargarJSON.Click += new System.EventHandler(this.btnCargarJSON_Click);

            // DataGridView
            this.dgvJSON = new System.Windows.Forms.DataGridView();
            this.dgvJSON.Location = new System.Drawing.Point(12, 70);
            this.dgvJSON.Name = "dgvJSON";
            this.dgvJSON.Size = new System.Drawing.Size(776, 368);
            this.dgvJSON.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvJSON.TabIndex = 2;

            // OpenFileDialog
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();

            // Add controls
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCargarJSON);
            this.Controls.Add(this.dgvJSON);
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCargarJSON;
        private System.Windows.Forms.DataGridView dgvJSON;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}


