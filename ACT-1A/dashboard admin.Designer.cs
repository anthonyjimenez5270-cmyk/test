namespace ACT_1A
{
    partial class dashboard_admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dashboard_admin));
            button1 = new Button();
            label1 = new Label();
            panel7 = new Panel();
            panel6 = new Panel();
            label2 = new Label();
            panel8 = new Panel();
            button3 = new Button();
            panel5 = new Panel();
            panel4 = new Panel();
            button2 = new Button();
            panel6.SuspendLayout();
            panel8.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(61, 14);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "all product";
            button1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(252, 23);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 9;
            label1.Text = "coffe shop name";
            // 
            // panel7
            // 
            panel7.Location = new Point(7, 304);
            panel7.Margin = new Padding(3, 2, 3, 2);
            panel7.Name = "panel7";
            panel7.Size = new Size(203, 50);
            panel7.TabIndex = 3;
            // 
            // panel6
            // 
            panel6.Controls.Add(button1);
            panel6.Location = new Point(7, 166);
            panel6.Margin = new Padding(3, 2, 3, 2);
            panel6.Name = "panel6";
            panel6.Size = new Size(203, 50);
            panel6.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 124);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 3;
            label2.Text = "category";
            // 
            // panel8
            // 
            panel8.Controls.Add(button3);
            panel8.Location = new Point(4, 235);
            panel8.Margin = new Padding(3, 2, 3, 2);
            panel8.Name = "panel8";
            panel8.Size = new Size(203, 50);
            panel8.TabIndex = 2;
            // 
            // button3
            // 
            button3.Location = new Point(49, 12);
            button3.Name = "button3";
            button3.Size = new Size(114, 23);
            button3.TabIndex = 15;
            button3.Text = "add product";
            button3.UseVisualStyleBackColor = true;
            // 
            // panel5
            // 
            panel5.BackgroundImage = (Image)resources.GetObject("panel5.BackgroundImage");
            panel5.BackgroundImageLayout = ImageLayout.Zoom;
            panel5.Location = new Point(31, 20);
            panel5.Margin = new Padding(3, 2, 3, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(136, 45);
            panel5.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Controls.Add(button2);
            panel4.Controls.Add(panel7);
            panel4.Controls.Add(panel6);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(panel8);
            panel4.Controls.Add(panel5);
            panel4.Location = new Point(12, 0);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(210, 545);
            panel4.TabIndex = 8;
            // 
            // button2
            // 
            button2.Location = new Point(42, 499);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 4;
            button2.Text = "logout";
            button2.UseVisualStyleBackColor = true;
            // 
            // dashboard_admin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 574);
            Controls.Add(label1);
            Controls.Add(panel4);
            Name = "dashboard_admin";
            Text = "dashboard_admin";
            panel6.ResumeLayout(false);
            panel8.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private Label label1;
        private Panel panel7;
        private Panel panel6;
        private Label label2;
        private Panel panel8;
        private Panel panel5;
        private Panel panel4;
        private Button button3;
        private Button button2;
    }
}