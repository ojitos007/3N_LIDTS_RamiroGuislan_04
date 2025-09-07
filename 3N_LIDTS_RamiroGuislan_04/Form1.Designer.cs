namespace _3N_RamiroGuislan_04
{
    partial class Form1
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.lbNombre = new System.Windows.Forms.Label();
            this.lbApellidos = new System.Windows.Forms.Label();
            this.lbTelefono = new System.Windows.Forms.Label();
            this.lbEstatura = new System.Windows.Forms.Label();
            this.lbEdad = new System.Windows.Forms.Label();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.tbApellidos = new System.Windows.Forms.TextBox();
            this.tbTelefono = new System.Windows.Forms.TextBox();
            this.tbEstatura = new System.Windows.Forms.TextBox();
            this.tbEdad = new System.Windows.Forms.TextBox();
            this.btGuardar = new System.Windows.Forms.Button();
            this.btBorrar = new System.Windows.Forms.Button();
            this.gbGenero = new System.Windows.Forms.GroupBox();
            this.rbMasculino = new System.Windows.Forms.RadioButton();
            this.rbFemenino = new System.Windows.Forms.RadioButton();
            this.gbGenero.SuspendLayout();
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue; // Fondo colorido
            this.ClientSize = new System.Drawing.Size(720, 500);
            this.Controls.Add(this.gbGenero);
            this.Controls.Add(this.btBorrar);
            this.Controls.Add(this.btGuardar);
            this.Controls.Add(this.tbEdad);
            this.Controls.Add(this.tbEstatura);
            this.Controls.Add(this.tbTelefono);
            this.Controls.Add(this.tbApellidos);
            this.Controls.Add(this.tbNombre);
            this.Controls.Add(this.lbEdad);
            this.Controls.Add(this.lbEstatura);
            this.Controls.Add(this.lbTelefono);
            this.Controls.Add(this.lbApellidos);
            this.Controls.Add(this.lbNombre);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.ForeColor = System.Drawing.Color.DarkBlue;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registro de Usuario";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbGenero.ResumeLayout(false);
            this.gbGenero.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

            // 
            // Labels
            // 
            this.lbNombre.AutoSize = true;
            this.lbNombre.Location = new System.Drawing.Point(120, 50);
            this.lbNombre.Text = "Nombre:";

            this.lbApellidos.AutoSize = true;
            this.lbApellidos.Location = new System.Drawing.Point(120, 90);
            this.lbApellidos.Text = "Apellidos:";

            this.lbTelefono.AutoSize = true;
            this.lbTelefono.Location = new System.Drawing.Point(120, 130);
            this.lbTelefono.Text = "Teléfono:";

            this.lbEstatura.AutoSize = true;
            this.lbEstatura.Location = new System.Drawing.Point(120, 170);
            this.lbEstatura.Text = "Estatura (cm):";

            this.lbEdad.AutoSize = true;
            this.lbEdad.Location = new System.Drawing.Point(120, 210);
            this.lbEdad.Text = "Edad:";
            // 
            // TextBox
            // 
            this.tbNombre.Location = new System.Drawing.Point(300, 50);
            this.tbNombre.Size = new System.Drawing.Size(200, 25);

            this.tbApellidos.Location = new System.Drawing.Point(300, 90);
            this.tbApellidos.Size = new System.Drawing.Size(200, 25);

            this.tbTelefono.Location = new System.Drawing.Point(300, 130);
            this.tbTelefono.Size = new System.Drawing.Size(200, 25);

            this.tbEstatura.Location = new System.Drawing.Point(300, 170);
            this.tbEstatura.Size = new System.Drawing.Size(200, 25);

            this.tbEdad.Location = new System.Drawing.Point(300, 210);
            this.tbEdad.Size = new System.Drawing.Size(200, 25);
            // 
            // Botones
            // 
            this.btGuardar.Location = new System.Drawing.Point(200, 400);
            this.btGuardar.Size = new System.Drawing.Size(100, 40);
            this.btGuardar.Text = "Guardar";
            this.btGuardar.BackColor = System.Drawing.Color.SeaGreen;
            this.btGuardar.ForeColor = System.Drawing.Color.White;
            this.btGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btGuardar.Click += new System.EventHandler(this.btGuardar_Click);

            this.btBorrar.Location = new System.Drawing.Point(360, 400);
            this.btBorrar.Size = new System.Drawing.Size(100, 40);
            this.btBorrar.Text = "Borrar";
            this.btBorrar.BackColor = System.Drawing.Color.IndianRed;
            this.btBorrar.ForeColor = System.Drawing.Color.White;
            this.btBorrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btBorrar.Click += new System.EventHandler(this.btBorrar_Click);
            // 
            // GroupBox Género
            // 
            this.gbGenero.Controls.Add(this.rbMasculino);
            this.gbGenero.Controls.Add(this.rbFemenino);
            this.gbGenero.Location = new System.Drawing.Point(200, 260);
            this.gbGenero.Size = new System.Drawing.Size(300, 100);
            this.gbGenero.Text = "Género";
            this.gbGenero.BackColor = System.Drawing.Color.LightYellow;
            // 
            // RadioButtons
            // 
            this.rbMasculino.AutoSize = true;
            this.rbMasculino.Location = new System.Drawing.Point(30, 40);
            this.rbMasculino.Text = "Masculino";

            this.rbFemenino.AutoSize = true;
            this.rbFemenino.Location = new System.Drawing.Point(160, 40);
            this.rbFemenino.Text = "Femenino";
        }

        #endregion

        private System.Windows.Forms.Label lbNombre;
        private System.Windows.Forms.Label lbApellidos;
        private System.Windows.Forms.Label lbTelefono;
        private System.Windows.Forms.Label lbEstatura;
        private System.Windows.Forms.Label lbEdad;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.TextBox tbApellidos;
        private System.Windows.Forms.TextBox tbTelefono;
        private System.Windows.Forms.TextBox tbEstatura;
        private System.Windows.Forms.TextBox tbEdad;
        private System.Windows.Forms.Button btGuardar;
        private System.Windows.Forms.Button btBorrar;
        private System.Windows.Forms.GroupBox gbGenero;
        private System.Windows.Forms.RadioButton rbFemenino;
        private System.Windows.Forms.RadioButton rbMasculino;
    }
}
