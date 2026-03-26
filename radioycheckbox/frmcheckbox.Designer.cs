namespace Radio_y_CheckBox
{
    partial class frmcheckbox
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkrefresco = new System.Windows.Forms.CheckBox();
            this.chkagua = new System.Windows.Forms.CheckBox();
            this.chkchocolate = new System.Windows.Forms.CheckBox();
            this.btntotal = new System.Windows.Forms.Button();
            this.btnlimpiar = new System.Windows.Forms.Button();
            this.btnsalir = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkchocolate);
            this.groupBox1.Controls.Add(this.chkagua);
            this.groupBox1.Controls.Add(this.chkrefresco);
            this.groupBox1.Location = new System.Drawing.Point(92, 146);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(256, 167);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Elija una opcion";
            // 
            // chkrefresco
            // 
            this.chkrefresco.AutoSize = true;
            this.chkrefresco.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkrefresco.Location = new System.Drawing.Point(17, 38);
            this.chkrefresco.Name = "chkrefresco";
            this.chkrefresco.Size = new System.Drawing.Size(170, 29);
            this.chkrefresco.TabIndex = 0;
            this.chkrefresco.Text = "refresco(L.25)";
            this.chkrefresco.UseVisualStyleBackColor = true;
            // 
            // chkagua
            // 
            this.chkagua.AutoSize = true;
            this.chkagua.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkagua.Location = new System.Drawing.Point(17, 81);
            this.chkagua.Name = "chkagua";
            this.chkagua.Size = new System.Drawing.Size(140, 29);
            this.chkagua.TabIndex = 1;
            this.chkagua.Text = "agua(L.15)";
            this.chkagua.UseVisualStyleBackColor = true;
            // 
            // chkchocolate
            // 
            this.chkchocolate.AutoSize = true;
            this.chkchocolate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkchocolate.Location = new System.Drawing.Point(17, 119);
            this.chkchocolate.Name = "chkchocolate";
            this.chkchocolate.Size = new System.Drawing.Size(185, 29);
            this.chkchocolate.TabIndex = 2;
            this.chkchocolate.Text = "chocolate(L.35)";
            this.chkchocolate.UseVisualStyleBackColor = true;
            // 
            // btntotal
            // 
            this.btntotal.Location = new System.Drawing.Point(76, 342);
            this.btntotal.Name = "btntotal";
            this.btntotal.Size = new System.Drawing.Size(75, 23);
            this.btntotal.TabIndex = 1;
            this.btntotal.Text = "Total";
            this.btntotal.UseVisualStyleBackColor = true;
            this.btntotal.Click += new System.EventHandler(this.btntotal_Click);
            // 
            // btnlimpiar
            // 
            this.btnlimpiar.Location = new System.Drawing.Point(219, 342);
            this.btnlimpiar.Name = "btnlimpiar";
            this.btnlimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnlimpiar.TabIndex = 2;
            this.btnlimpiar.Text = "Limpiar";
            this.btnlimpiar.UseVisualStyleBackColor = true;
            this.btnlimpiar.Click += new System.EventHandler(this.btnlimpiar_Click);
            // 
            // btnsalir
            // 
            this.btnsalir.Location = new System.Drawing.Point(350, 342);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Size = new System.Drawing.Size(75, 23);
            this.btnsalir.TabIndex = 3;
            this.btnsalir.Text = "Salir";
            this.btnsalir.UseVisualStyleBackColor = true;
            this.btnsalir.Click += new System.EventHandler(this.button3_Click);
            // 
            // frmcheckbox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 450);
            this.Controls.Add(this.btnsalir);
            this.Controls.Add(this.btnlimpiar);
            this.Controls.Add(this.btntotal);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmcheckbox";
            this.Text = "frmcheckbox";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkchocolate;
        private System.Windows.Forms.CheckBox chkagua;
        private System.Windows.Forms.CheckBox chkrefresco;
        private System.Windows.Forms.Button btntotal;
        private System.Windows.Forms.Button btnlimpiar;
        private System.Windows.Forms.Button btnsalir;
    }
}