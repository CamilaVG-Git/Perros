namespace Perros
{
    partial class frm_Perros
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
            this.lbl_Nombre = new System.Windows.Forms.Label();
            this.lbl_Raza = new System.Windows.Forms.Label();
            this.lbl_Acción = new System.Windows.Forms.Label();
            this.txt_Nombre = new System.Windows.Forms.TextBox();
            this.txt_Raza = new System.Windows.Forms.TextBox();
            this.cmb_Acción = new System.Windows.Forms.ComboBox();
            this.btn_Crear = new System.Windows.Forms.Button();
            this.lbl_Mensaje = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_Nombre
            // 
            this.lbl_Nombre.AutoSize = true;
            this.lbl_Nombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Nombre.Location = new System.Drawing.Point(39, 56);
            this.lbl_Nombre.Name = "lbl_Nombre";
            this.lbl_Nombre.Size = new System.Drawing.Size(107, 29);
            this.lbl_Nombre.TabIndex = 0;
            this.lbl_Nombre.Text = "Nombre";
            // 
            // lbl_Raza
            // 
            this.lbl_Raza.AutoSize = true;
            this.lbl_Raza.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Raza.Location = new System.Drawing.Point(316, 56);
            this.lbl_Raza.Name = "lbl_Raza";
            this.lbl_Raza.Size = new System.Drawing.Size(71, 29);
            this.lbl_Raza.TabIndex = 1;
            this.lbl_Raza.Text = "Raza";
            // 
            // lbl_Acción
            // 
            this.lbl_Acción.AutoSize = true;
            this.lbl_Acción.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Acción.Location = new System.Drawing.Point(574, 56);
            this.lbl_Acción.Name = "lbl_Acción";
            this.lbl_Acción.Size = new System.Drawing.Size(91, 29);
            this.lbl_Acción.TabIndex = 2;
            this.lbl_Acción.Text = "Acción";
            // 
            // txt_Nombre
            // 
            this.txt_Nombre.Location = new System.Drawing.Point(43, 116);
            this.txt_Nombre.Multiline = true;
            this.txt_Nombre.Name = "txt_Nombre";
            this.txt_Nombre.Size = new System.Drawing.Size(172, 30);
            this.txt_Nombre.TabIndex = 3;
            // 
            // txt_Raza
            // 
            this.txt_Raza.Location = new System.Drawing.Point(320, 116);
            this.txt_Raza.Multiline = true;
            this.txt_Raza.Name = "txt_Raza";
            this.txt_Raza.Size = new System.Drawing.Size(186, 30);
            this.txt_Raza.TabIndex = 4;
            // 
            // cmb_Acción
            // 
            this.cmb_Acción.FormattingEnabled = true;
            this.cmb_Acción.Items.AddRange(new object[] {
            "Ladrar",
            "Correr"});
            this.cmb_Acción.Location = new System.Drawing.Point(578, 116);
            this.cmb_Acción.Name = "cmb_Acción";
            this.cmb_Acción.Size = new System.Drawing.Size(182, 28);
            this.cmb_Acción.TabIndex = 5;
            this.cmb_Acción.SelectedIndexChanged += new System.EventHandler(this.cmb_Acción_SelectedIndexChanged);
            // 
            // btn_Crear
            // 
            this.btn_Crear.Location = new System.Drawing.Point(310, 190);
            this.btn_Crear.Name = "btn_Crear";
            this.btn_Crear.Size = new System.Drawing.Size(207, 51);
            this.btn_Crear.TabIndex = 6;
            this.btn_Crear.Text = "Crear";
            this.btn_Crear.UseVisualStyleBackColor = true;
            this.btn_Crear.Click += new System.EventHandler(this.btn_Crear_Click);
            // 
            // lbl_Mensaje
            // 
            this.lbl_Mensaje.AutoSize = true;
            this.lbl_Mensaje.Location = new System.Drawing.Point(202, 279);
            this.lbl_Mensaje.Name = "lbl_Mensaje";
            this.lbl_Mensaje.Size = new System.Drawing.Size(0, 20);
            this.lbl_Mensaje.TabIndex = 7;
            // 
            // frm_Perros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 332);
            this.Controls.Add(this.lbl_Mensaje);
            this.Controls.Add(this.btn_Crear);
            this.Controls.Add(this.cmb_Acción);
            this.Controls.Add(this.txt_Raza);
            this.Controls.Add(this.txt_Nombre);
            this.Controls.Add(this.lbl_Acción);
            this.Controls.Add(this.lbl_Raza);
            this.Controls.Add(this.lbl_Nombre);
            this.Name = "frm_Perros";
            this.Text = "Perros";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Nombre;
        private System.Windows.Forms.Label lbl_Raza;
        private System.Windows.Forms.Label lbl_Acción;
        private System.Windows.Forms.TextBox txt_Nombre;
        private System.Windows.Forms.TextBox txt_Raza;
        private System.Windows.Forms.ComboBox cmb_Acción;
        private System.Windows.Forms.Button btn_Crear;
        private System.Windows.Forms.Label lbl_Mensaje;
    }
}

