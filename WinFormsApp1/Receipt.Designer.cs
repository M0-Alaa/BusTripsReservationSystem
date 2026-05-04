namespace WinFormsApp1
{
    partial class Receipt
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
            toal_amount = new TextBox();
            seat_number = new Label();
            label2 = new Label();
            num_seats_IN = new TextBox();
            label3 = new Label();
            discount = new TextBox();
            label4 = new Label();
            final_pay = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // toal_amount
            // 
            toal_amount.Location = new Point(230, 102);
            toal_amount.Name = "toal_amount";
            toal_amount.ReadOnly = true;
            toal_amount.Size = new Size(125, 27);
            toal_amount.TabIndex = 0;
            toal_amount.Text = "0";
            toal_amount.TextChanged += toal_amount_TextChanged;
            // 
            // seat_number
            // 
            seat_number.AutoSize = true;
            seat_number.Location = new Point(92, 48);
            seat_number.Name = "seat_number";
            seat_number.Size = new Size(115, 20);
            seat_number.TabIndex = 1;
            seat_number.Text = "number of seats";
            seat_number.TextAlign = ContentAlignment.TopCenter;
            seat_number.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(92, 109);
            label2.Name = "label2";
            label2.Size = new Size(99, 20);
            label2.TabIndex = 2;
            label2.Text = "total amount ";
            label2.Click += label2_Click;
            // 
            // num_seats_IN
            // 
            num_seats_IN.Location = new Point(230, 41);
            num_seats_IN.Name = "num_seats_IN";
            num_seats_IN.Size = new Size(125, 27);
            num_seats_IN.TabIndex = 3;
            num_seats_IN.Text = "0";
            num_seats_IN.TextChanged += num_seats_IN_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(92, 160);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 5;
            label3.Text = "Discount";
            label3.Click += label3_Click;
            // 
            // discount
            // 
            discount.Location = new Point(230, 153);
            discount.Name = "discount";
            discount.ReadOnly = true;
            discount.Size = new Size(125, 27);
            discount.TabIndex = 4;
            discount.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(92, 211);
            label4.Name = "label4";
            label4.Size = new Size(137, 20);
            label4.TabIndex = 7;
            label4.Text = "price after discount";
            label4.Click += label4_Click;
            // 
            // final_pay
            // 
            final_pay.Location = new Point(230, 204);
            final_pay.Name = "final_pay";
            final_pay.ReadOnly = true;
            final_pay.Size = new Size(125, 27);
            final_pay.TabIndex = 6;
            final_pay.Text = "0";
            final_pay.TextChanged += textBox4_TextChanged;
            // 
            // button1
            // 
            button1.Location = new Point(230, 260);
            button1.Name = "button1";
            button1.Size = new Size(125, 29);
            button1.TabIndex = 8;
            button1.Text = "pay";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Receipt
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(final_pay);
            Controls.Add(label3);
            Controls.Add(discount);
            Controls.Add(num_seats_IN);
            Controls.Add(label2);
            Controls.Add(seat_number);
            Controls.Add(toal_amount);
            Name = "Receipt";
            Text = "Receipt";
            Load += Receipt_Load;
            TextChanged += seats_num_change;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox toal_amount;
        private Label seat_number;
        private Label label2;
        private TextBox num_seats_IN;
        private Label label3;
        private TextBox discount;
        private Label label4;
        private TextBox final_pay;
        private Button button1;
    }
}