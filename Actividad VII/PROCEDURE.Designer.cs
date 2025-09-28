
namespace Actividad_VII
{
    partial class PROCEDURE
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnShow = new Button();
            btnUpdate = new Button();
            btnInsert = new Button();
            IDBox = new TextBox();
            label1 = new Label();
            label3 = new Label();
            Stock_Box = new TextBox();
            label4 = new Label();
            Price_Box = new TextBox();
            Prod = new Label();
            Prod_Box = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(457, 354);
            dataGridView1.TabIndex = 0;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(478, 12);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(107, 40);
            btnShow.TabIndex = 1;
            btnShow.Text = "Mostrar";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(478, 65);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(107, 40);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Actualizar";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(478, 118);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(107, 40);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "Insertar";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // IDBox
            // 
            IDBox.Location = new Point(478, 193);
            IDBox.Name = "IDBox";
            IDBox.Size = new Size(107, 23);
            IDBox.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(478, 172);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 5;
            label1.Text = "ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(478, 275);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 9;
            label3.Text = "Stock";
            // 
            // Stock_Box
            // 
            Stock_Box.Location = new Point(478, 296);
            Stock_Box.Name = "Stock_Box";
            Stock_Box.Size = new Size(107, 23);
            Stock_Box.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(478, 322);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 11;
            label4.Text = "Precio";
            // 
            // Price_Box
            // 
            Price_Box.Location = new Point(478, 343);
            Price_Box.Name = "Price_Box";
            Price_Box.Size = new Size(107, 23);
            Price_Box.TabIndex = 10;
            // 
            // Prod
            // 
            Prod.AutoSize = true;
            Prod.Location = new Point(478, 224);
            Prod.Name = "Prod";
            Prod.Size = new Size(56, 15);
            Prod.TabIndex = 13;
            Prod.Text = "Producto";
            // 
            // Prod_Box
            // 
            Prod_Box.Location = new Point(478, 245);
            Prod_Box.Name = "Prod_Box";
            Prod_Box.Size = new Size(107, 23);
            Prod_Box.TabIndex = 12;
            // 
            // PROCEDURE
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(599, 390);
            Controls.Add(Prod);
            Controls.Add(Prod_Box);
            Controls.Add(label4);
            Controls.Add(Price_Box);
            Controls.Add(label3);
            Controls.Add(Stock_Box);
            Controls.Add(label1);
            Controls.Add(IDBox);
            Controls.Add(btnInsert);
            Controls.Add(btnUpdate);
            Controls.Add(btnShow);
            Controls.Add(dataGridView1);
            Name = "PROCEDURE";
            Text = "Prueba de procedimiento almancenado";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnShow;
        private Button btnUpdate;
        private Button btnInsert;
        private TextBox IDBox;
        private Label label1;
        private Label label3;
        private TextBox Stock_Box;
        private Label label4;
        private TextBox Price_Box;
        private Label Prod;
        private TextBox Prod_Box;
    }
}
