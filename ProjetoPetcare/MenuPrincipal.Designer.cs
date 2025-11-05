namespace ProjetoPetcare
{
    partial class frmMenuPrincipal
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
            this.LblUsuario = new System.Windows.Forms.Label();
            this.btnCadastroCliente = new System.Windows.Forms.Button();
            this.btnCadastroAnimal = new System.Windows.Forms.Button();
            this.btnCadastroVeterianario = new System.Windows.Forms.Button();
            this.btnProdutos = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LblUsuario
            // 
            this.LblUsuario.AutoSize = true;
            this.LblUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblUsuario.Location = new System.Drawing.Point(349, 79);
            this.LblUsuario.Name = "LblUsuario";
            this.LblUsuario.Size = new System.Drawing.Size(63, 16);
            this.LblUsuario.TabIndex = 5;
            this.LblUsuario.Text = "PetCare";
            // 
            // btnCadastroCliente
            // 
            this.btnCadastroCliente.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnCadastroCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastroCliente.Location = new System.Drawing.Point(272, 112);
            this.btnCadastroCliente.Name = "btnCadastroCliente";
            this.btnCadastroCliente.Size = new System.Drawing.Size(224, 48);
            this.btnCadastroCliente.TabIndex = 6;
            this.btnCadastroCliente.Text = "Cadastro Cliente";
            this.btnCadastroCliente.UseVisualStyleBackColor = false;
            this.btnCadastroCliente.Click += new System.EventHandler(this.btnCadastroCliente_Click);
            // 
            // btnCadastroAnimal
            // 
            this.btnCadastroAnimal.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnCadastroAnimal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastroAnimal.Location = new System.Drawing.Point(272, 166);
            this.btnCadastroAnimal.Name = "btnCadastroAnimal";
            this.btnCadastroAnimal.Size = new System.Drawing.Size(224, 48);
            this.btnCadastroAnimal.TabIndex = 7;
            this.btnCadastroAnimal.Text = "Cadastro Animal";
            this.btnCadastroAnimal.UseVisualStyleBackColor = false;
            this.btnCadastroAnimal.Click += new System.EventHandler(this.btnCadastroAnimal_Click);
            // 
            // btnCadastroVeterianario
            // 
            this.btnCadastroVeterianario.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnCadastroVeterianario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCadastroVeterianario.Location = new System.Drawing.Point(272, 220);
            this.btnCadastroVeterianario.Name = "btnCadastroVeterianario";
            this.btnCadastroVeterianario.Size = new System.Drawing.Size(224, 48);
            this.btnCadastroVeterianario.TabIndex = 8;
            this.btnCadastroVeterianario.Text = "Cadastro Veterinario";
            this.btnCadastroVeterianario.UseVisualStyleBackColor = false;
            this.btnCadastroVeterianario.Click += new System.EventHandler(this.btnCadastroVeterianario_Click);
            // 
            // btnProdutos
            // 
            this.btnProdutos.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnProdutos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProdutos.Location = new System.Drawing.Point(272, 274);
            this.btnProdutos.Name = "btnProdutos";
            this.btnProdutos.Size = new System.Drawing.Size(224, 48);
            this.btnProdutos.TabIndex = 9;
            this.btnProdutos.Text = "Produtos";
            this.btnProdutos.UseVisualStyleBackColor = false;
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.LightSlateGray;
            this.btnSair.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSair.Location = new System.Drawing.Point(272, 328);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(224, 48);
            this.btnSair.TabIndex = 10;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // frmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnProdutos);
            this.Controls.Add(this.btnCadastroVeterianario);
            this.Controls.Add(this.btnCadastroAnimal);
            this.Controls.Add(this.btnCadastroCliente);
            this.Controls.Add(this.LblUsuario);
            this.Name = "frmMenuPrincipal";
            this.Text = "MenuPrincipal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblUsuario;
        private System.Windows.Forms.Button btnCadastroCliente;
        private System.Windows.Forms.Button btnCadastroAnimal;
        private System.Windows.Forms.Button btnCadastroVeterianario;
        private System.Windows.Forms.Button btnProdutos;
        private System.Windows.Forms.Button btnSair;
    }
}