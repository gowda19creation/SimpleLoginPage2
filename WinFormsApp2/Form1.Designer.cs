namespace WinFormsApp2
{
    partial class Form1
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
            label1 = new Label();
            username = new Label();
            password = new Label();
            cancel = new Button();
            click = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(194, 34);
            label1.Name = "label1";
            label1.Size = new Size(222, 25);
            label1.TabIndex = 0;
            label1.Text = "Welcome to Login Page";
            // 
            // username
            // 
            username.AutoSize = true;
            username.Location = new Point(70, 122);
            username.Name = "username";
            username.Size = new Size(68, 15);
            username.TabIndex = 1;
            username.Text = "UserName :";
            // 
            // password
            // 
            password.AutoSize = true;
            password.Location = new Point(72, 178);
            password.Name = "password";
            password.Size = new Size(63, 15);
            password.TabIndex = 2;
            password.Text = "password :";
            // 
            // cancel
            // 
            cancel.Location = new Point(126, 243);
            cancel.Name = "cancel";
            cancel.Size = new Size(75, 23);
            cancel.TabIndex = 3;
            cancel.Text = "Cancel";
            cancel.UseVisualStyleBackColor = true;
            cancel.Click += cancel_Click;
            // 
            // click
            // 
            click.Location = new Point(268, 243);
            click.Name = "click";
            click.Size = new Size(75, 23);
            click.TabIndex = 4;
            click.Text = "Login";
            click.UseVisualStyleBackColor = true;
            click.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(181, 127);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(162, 23);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(181, 175);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(162, 23);
            textBox2.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(click);
            Controls.Add(cancel);
            Controls.Add(password);
            Controls.Add(username);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label username;
        private Label password;
        private Button cancel;
        private Button click;
        private TextBox textBox1;
        private TextBox textBox2;
    }
}
