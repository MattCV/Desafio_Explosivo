namespace Desafío_Explosivo
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.btnIniciarSesion = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnEst = new System.Windows.Forms.Button();
            this.btnDificil = new System.Windows.Forms.Button();
            this.btnMedio = new System.Windows.Forms.Button();
            this.btnFacil = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnIniciarSesion
            // 
            this.btnIniciarSesion.Font = new System.Drawing.Font("Cooper Black", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIniciarSesion.Location = new System.Drawing.Point(29, 64);
            this.btnIniciarSesion.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnIniciarSesion.Name = "btnIniciarSesion";
            this.btnIniciarSesion.Size = new System.Drawing.Size(123, 46);
            this.btnIniciarSesion.TabIndex = 6;
            this.btnIniciarSesion.Text = "Iniciar Sesion";
            this.btnIniciarSesion.UseVisualStyleBackColor = true;
            this.btnIniciarSesion.Click += new System.EventHandler(this.btnIniciarSesion_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Desafío_Explosivo.Properties.Resources.Icono_omg_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(440, 599);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(239, 129);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            // 
            // btnEst
            // 
            this.btnEst.Font = new System.Drawing.Font("Cooper Black", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEst.Image = global::Desafío_Explosivo.Properties.Resources.Icono_Est_removebg_preview;
            this.btnEst.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEst.Location = new System.Drawing.Point(403, 490);
            this.btnEst.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEst.Name = "btnEst";
            this.btnEst.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnEst.Size = new System.Drawing.Size(319, 82);
            this.btnEst.TabIndex = 4;
            this.btnEst.Text = "       Estadísticas";
            this.btnEst.UseVisualStyleBackColor = true;
            this.btnEst.Click += new System.EventHandler(this.btnEst_Click);
            // 
            // btnDificil
            // 
            this.btnDificil.Font = new System.Drawing.Font("Cooper Black", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDificil.Image = global::Desafío_Explosivo.Properties.Resources.Icono_Difícil_removebg_preview;
            this.btnDificil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDificil.Location = new System.Drawing.Point(403, 333);
            this.btnDificil.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDificil.Name = "btnDificil";
            this.btnDificil.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnDificil.Size = new System.Drawing.Size(319, 104);
            this.btnDificil.TabIndex = 3;
            this.btnDificil.Text = "       Difícil";
            this.btnDificil.UseVisualStyleBackColor = true;
            this.btnDificil.Click += new System.EventHandler(this.btnDificil_Click);
            // 
            // btnMedio
            // 
            this.btnMedio.Font = new System.Drawing.Font("Cooper Black", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMedio.Image = global::Desafío_Explosivo.Properties.Resources.Icono_Medio_removebg_preview;
            this.btnMedio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMedio.Location = new System.Drawing.Point(563, 210);
            this.btnMedio.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMedio.Name = "btnMedio";
            this.btnMedio.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnMedio.Size = new System.Drawing.Size(319, 95);
            this.btnMedio.TabIndex = 2;
            this.btnMedio.Text = "       Medio";
            this.btnMedio.UseVisualStyleBackColor = true;
            this.btnMedio.Click += new System.EventHandler(this.btnMedio_Click);
            // 
            // btnFacil
            // 
            this.btnFacil.Font = new System.Drawing.Font("Cooper Black", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFacil.Image = global::Desafío_Explosivo.Properties.Resources.Icono_Fácil_removebg_preview;
            this.btnFacil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFacil.Location = new System.Drawing.Point(196, 210);
            this.btnFacil.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnFacil.Name = "btnFacil";
            this.btnFacil.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnFacil.Size = new System.Drawing.Size(319, 95);
            this.btnFacil.TabIndex = 1;
            this.btnFacil.Text = "       Fácil";
            this.btnFacil.UseVisualStyleBackColor = true;
            this.btnFacil.Click += new System.EventHandler(this.btnFacil_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Desafío_Explosivo.Properties.Resources.Logo_SloganF;
            this.pictureBox1.Location = new System.Drawing.Point(196, 38);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(695, 110);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1089, 764);
            this.Controls.Add(this.btnIniciarSesion);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnEst);
            this.Controls.Add(this.btnDificil);
            this.Controls.Add(this.btnMedio);
            this.Controls.Add(this.btnFacil);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menú";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnFacil;
        private System.Windows.Forms.Button btnMedio;
        private System.Windows.Forms.Button btnDificil;
        private System.Windows.Forms.Button btnEst;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnIniciarSesion;
    }
}

