namespace BasicCalculator
{
    partial class FrmBasicCalculator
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtNumber1 = new TextBox();
            cboOperator = new ComboBox();
            txtNumber2 = new TextBox();
            pnlTotal = new Panel();
            lblResult = new Label();
            lblTotal = new Label();
            btnCompute = new Button();
            pnlTotal.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 37);
            label1.Name = "label1";
            label1.Size = new Size(171, 24);
            label1.TabIndex = 0;
            label1.Text = "Basic Calculator";
            // 
            // txtNumber1
            // 
            txtNumber1.Font = new Font("Verdana", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumber1.Location = new Point(23, 80);
            txtNumber1.Multiline = true;
            txtNumber1.Name = "txtNumber1";
            txtNumber1.Size = new Size(286, 51);
            txtNumber1.TabIndex = 1;
            txtNumber1.Text = "0";
            txtNumber1.TextAlign = HorizontalAlignment.Right;
            // 
            // cboOperator
            // 
            cboOperator.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOperator.FormattingEnabled = true;
            cboOperator.Items.AddRange(new object[] { "+", "-", "*", "/" });
            cboOperator.Location = new Point(136, 146);
            cboOperator.Name = "cboOperator";
            cboOperator.Size = new Size(58, 28);
            cboOperator.TabIndex = 2;
            // 
            // txtNumber2
            // 
            txtNumber2.Font = new Font("Verdana", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNumber2.Location = new Point(25, 197);
            txtNumber2.Multiline = true;
            txtNumber2.Name = "txtNumber2";
            txtNumber2.Size = new Size(286, 51);
            txtNumber2.TabIndex = 3;
            txtNumber2.Text = "0";
            txtNumber2.TextAlign = HorizontalAlignment.Right;
            // 
            // pnlTotal
            // 
            pnlTotal.BackColor = SystemColors.ActiveCaptionText;
            pnlTotal.Controls.Add(lblResult);
            pnlTotal.Controls.Add(lblTotal);
            pnlTotal.Location = new Point(25, 268);
            pnlTotal.Name = "pnlTotal";
            pnlTotal.Size = new Size(286, 96);
            pnlTotal.TabIndex = 4;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Verdana", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.ForeColor = Color.Lime;
            lblResult.Location = new Point(3, 35);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(40, 41);
            lblResult.TabIndex = 7;
            lblResult.Text = "0";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Tahoma", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.Lime;
            lblTotal.Location = new Point(3, 2);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(56, 22);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Total:";
            // 
            // btnCompute
            // 
            btnCompute.Font = new Font("Malgun Gothic", 10F);
            btnCompute.Location = new Point(126, 370);
            btnCompute.Name = "btnCompute";
            btnCompute.Size = new Size(94, 39);
            btnCompute.TabIndex = 5;
            btnCompute.Text = "Compute";
            btnCompute.UseVisualStyleBackColor = true;
            btnCompute.Click += btnCompute_Click;
            // 
            // FrmBasicCalculator
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(353, 421);
            Controls.Add(btnCompute);
            Controls.Add(pnlTotal);
            Controls.Add(txtNumber2);
            Controls.Add(cboOperator);
            Controls.Add(txtNumber1);
            Controls.Add(label1);
            Name = "FrmBasicCalculator";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmBasicCalculator";
            Load += FrmBasicCalculator_Load;
            pnlTotal.ResumeLayout(false);
            pnlTotal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNumber1;
        private ComboBox cboOperator;
        private TextBox txtNumber2;
        private Panel pnlTotal;
        private Button btnCompute;
        private Label lblTotal;
        private Label lblResult;
    }
}