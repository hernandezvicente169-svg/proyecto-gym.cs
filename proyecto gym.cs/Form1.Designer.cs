namespace proyecto_gym.cs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pbLogoGimnasio = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSocio = new System.Windows.Forms.Button();
            this.btnPlan = new System.Windows.Forms.Button();
            this.btnResumen = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblEstadoGimnasio = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoGimnasio)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.RoyalBlue;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(801, 61);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(177, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(325, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "SISTEMA DE  MEMBRESIA DE GIMNASIO";
            // 
            // pbLogoGimnasio
            // 
            this.pbLogoGimnasio.Image = ((System.Drawing.Image)(resources.GetObject("pbLogoGimnasio.Image")));
            this.pbLogoGimnasio.InitialImage = null;
            this.pbLogoGimnasio.Location = new System.Drawing.Point(32, 93);
            this.pbLogoGimnasio.Name = "pbLogoGimnasio";
            this.pbLogoGimnasio.Size = new System.Drawing.Size(165, 133);
            this.pbLogoGimnasio.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogoGimnasio.TabIndex = 1;
            this.pbLogoGimnasio.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(70, 229);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Fitnes center";
            // 
            // btnSocio
            // 
            this.btnSocio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSocio.Location = new System.Drawing.Point(249, 93);
            this.btnSocio.Name = "btnSocio";
            this.btnSocio.Size = new System.Drawing.Size(210, 23);
            this.btnSocio.TabIndex = 3;
            this.btnSocio.Text = "1. Datos del Socio";
            this.btnSocio.UseVisualStyleBackColor = true;
            // 
            // btnPlan
            // 
            this.btnPlan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlan.Location = new System.Drawing.Point(249, 135);
            this.btnPlan.Name = "btnPlan";
            this.btnPlan.Size = new System.Drawing.Size(210, 23);
            this.btnPlan.TabIndex = 4;
            this.btnPlan.Text = " 2. Plan y Cobro";
            this.btnPlan.UseVisualStyleBackColor = true;
            // 
            // btnResumen
            // 
            this.btnResumen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResumen.Location = new System.Drawing.Point(249, 181);
            this.btnResumen.Name = "btnResumen";
            this.btnResumen.Size = new System.Drawing.Size(210, 23);
            this.btnResumen.TabIndex = 5;
            this.btnResumen.Text = "3. Resumen de Membresia";
            this.btnResumen.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.Location = new System.Drawing.Point(249, 228);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(210, 23);
            this.btnSalir.TabIndex = 6;
            this.btnSalir.Text = "4. Salir del Sistema";
            this.btnSalir.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.panel2.Controls.Add(this.lblEstadoGimnasio);
            this.panel2.Location = new System.Drawing.Point(-1, 289);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(639, 43);
            this.panel2.TabIndex = 7;
            // 
            // lblEstadoGimnasio
            // 
            this.lblEstadoGimnasio.AutoSize = true;
            this.lblEstadoGimnasio.Location = new System.Drawing.Point(14, 23);
            this.lblEstadoGimnasio.Name = "lblEstadoGimnasio";
            this.lblEstadoGimnasio.Size = new System.Drawing.Size(298, 13);
            this.lblEstadoGimnasio.TabIndex = 0;
            this.lblEstadoGimnasio.Text = "Socio: Socio General | Plan: Plan Mensual Estandar | Total: L.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(639, 336);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnResumen);
            this.Controls.Add(this.btnPlan);
            this.Controls.Add(this.btnSocio);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pbLogoGimnasio);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoGimnasio)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pbLogoGimnasio;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSocio;
        private System.Windows.Forms.Button btnPlan;
        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblEstadoGimnasio;
    }
}

