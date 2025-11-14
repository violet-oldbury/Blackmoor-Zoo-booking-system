namespace blackmoor_zoo
{
    partial class booking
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(booking));
            this.buttonback = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.purchase = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pluschild = new System.Windows.Forms.Button();
            this.minuschild = new System.Windows.Forms.Button();
            this.plusadult = new System.Windows.Forms.Button();
            this.plusfam = new System.Windows.Forms.Button();
            this.minusadult = new System.Windows.Forms.Button();
            this.minusfam = new System.Windows.Forms.Button();
            this.childnum = new System.Windows.Forms.Label();
            this.adultnum = new System.Windows.Forms.Label();
            this.famnum = new System.Windows.Forms.Label();
            this.amount = new System.Windows.Forms.Label();
            this.calender = new System.Windows.Forms.MonthCalendar();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonback
            // 
            this.buttonback.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(104)))), ((int)(((byte)(56)))));
            this.buttonback.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonback.Location = new System.Drawing.Point(0, 0);
            this.buttonback.Name = "buttonback";
            this.buttonback.Size = new System.Drawing.Size(75, 23);
            this.buttonback.TabIndex = 7;
            this.buttonback.Text = "back";
            this.buttonback.UseVisualStyleBackColor = false;
            this.buttonback.Click += new System.EventHandler(this.buttonback_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(801, 451);
            this.pictureBox1.TabIndex = 53;
            this.pictureBox1.TabStop = false;
            // 
            // purchase
            // 
            this.purchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(104)))), ((int)(((byte)(56)))));
            this.purchase.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.purchase.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchase.Location = new System.Drawing.Point(331, 392);
            this.purchase.Name = "purchase";
            this.purchase.Size = new System.Drawing.Size(136, 46);
            this.purchase.TabIndex = 38;
            this.purchase.Text = "purchase";
            this.purchase.UseVisualStyleBackColor = false;
            this.purchase.Click += new System.EventHandler(this.purchase_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(149)))), ((int)(((byte)(66)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(125, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 24);
            this.label1.TabIndex = 39;
            this.label1.Text = "child ticket";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(149)))), ((int)(((byte)(66)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(328, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 24);
            this.label2.TabIndex = 40;
            this.label2.Text = "adult ticket";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(149)))), ((int)(((byte)(66)))));
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(540, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 24);
            this.label3.TabIndex = 41;
            this.label3.Text = "family ticket";
            // 
            // pluschild
            // 
            this.pluschild.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(104)))), ((int)(((byte)(56)))));
            this.pluschild.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.pluschild.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pluschild.Location = new System.Drawing.Point(228, 47);
            this.pluschild.Name = "pluschild";
            this.pluschild.Size = new System.Drawing.Size(22, 23);
            this.pluschild.TabIndex = 42;
            this.pluschild.Text = "+";
            this.pluschild.UseVisualStyleBackColor = false;
            this.pluschild.Click += new System.EventHandler(this.pluschild_Click);
            // 
            // minuschild
            // 
            this.minuschild.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(104)))), ((int)(((byte)(56)))));
            this.minuschild.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.minuschild.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minuschild.Location = new System.Drawing.Point(228, 76);
            this.minuschild.Name = "minuschild";
            this.minuschild.Size = new System.Drawing.Size(22, 23);
            this.minuschild.TabIndex = 43;
            this.minuschild.Text = "-";
            this.minuschild.UseVisualStyleBackColor = false;
            this.minuschild.Click += new System.EventHandler(this.minuschild_Click);
            // 
            // plusadult
            // 
            this.plusadult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(104)))), ((int)(((byte)(56)))));
            this.plusadult.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.plusadult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.plusadult.Location = new System.Drawing.Point(431, 110);
            this.plusadult.Name = "plusadult";
            this.plusadult.Size = new System.Drawing.Size(22, 23);
            this.plusadult.TabIndex = 44;
            this.plusadult.Text = "+";
            this.plusadult.UseVisualStyleBackColor = false;
            this.plusadult.Click += new System.EventHandler(this.plusadult_Click);
            // 
            // plusfam
            // 
            this.plusfam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(104)))), ((int)(((byte)(56)))));
            this.plusfam.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.plusfam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.plusfam.Location = new System.Drawing.Point(646, 47);
            this.plusfam.Name = "plusfam";
            this.plusfam.Size = new System.Drawing.Size(22, 23);
            this.plusfam.TabIndex = 45;
            this.plusfam.Text = "+";
            this.plusfam.UseVisualStyleBackColor = false;
            this.plusfam.Click += new System.EventHandler(this.plusfam_Click);
            // 
            // minusadult
            // 
            this.minusadult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(104)))), ((int)(((byte)(56)))));
            this.minusadult.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.minusadult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minusadult.Location = new System.Drawing.Point(431, 139);
            this.minusadult.Name = "minusadult";
            this.minusadult.Size = new System.Drawing.Size(22, 23);
            this.minusadult.TabIndex = 46;
            this.minusadult.Text = "-";
            this.minusadult.UseVisualStyleBackColor = false;
            this.minusadult.Click += new System.EventHandler(this.minusadult_Click);
            // 
            // minusfam
            // 
            this.minusfam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(104)))), ((int)(((byte)(56)))));
            this.minusfam.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.minusfam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minusfam.Location = new System.Drawing.Point(646, 76);
            this.minusfam.Name = "minusfam";
            this.minusfam.Size = new System.Drawing.Size(22, 23);
            this.minusfam.TabIndex = 47;
            this.minusfam.Text = "-";
            this.minusfam.UseVisualStyleBackColor = false;
            this.minusfam.Click += new System.EventHandler(this.minusfam_Click);
            // 
            // childnum
            // 
            this.childnum.AutoSize = true;
            this.childnum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(149)))), ((int)(((byte)(66)))));
            this.childnum.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.childnum.Location = new System.Drawing.Point(256, 59);
            this.childnum.Name = "childnum";
            this.childnum.Size = new System.Drawing.Size(20, 24);
            this.childnum.TabIndex = 48;
            this.childnum.Text = "0";
            // 
            // adultnum
            // 
            this.adultnum.AutoSize = true;
            this.adultnum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(149)))), ((int)(((byte)(66)))));
            this.adultnum.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adultnum.Location = new System.Drawing.Point(459, 122);
            this.adultnum.Name = "adultnum";
            this.adultnum.Size = new System.Drawing.Size(20, 24);
            this.adultnum.TabIndex = 49;
            this.adultnum.Text = "0";
            // 
            // famnum
            // 
            this.famnum.AutoSize = true;
            this.famnum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(149)))), ((int)(((byte)(66)))));
            this.famnum.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.famnum.Location = new System.Drawing.Point(674, 59);
            this.famnum.Name = "famnum";
            this.famnum.Size = new System.Drawing.Size(20, 24);
            this.famnum.TabIndex = 50;
            this.famnum.Text = "0";
            // 
            // amount
            // 
            this.amount.AutoSize = true;
            this.amount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(149)))), ((int)(((byte)(66)))));
            this.amount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amount.Location = new System.Drawing.Point(370, 365);
            this.amount.Name = "amount";
            this.amount.Size = new System.Drawing.Size(55, 24);
            this.amount.TabIndex = 51;
            this.amount.Text = "£0.00";
            // 
            // calender
            // 
            this.calender.Location = new System.Drawing.Point(271, 174);
            this.calender.Name = "calender";
            this.calender.TabIndex = 52;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(149)))), ((int)(((byte)(66)))));
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(321, 0);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(171, 74);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 54;
            this.pictureBox6.TabStop = false;
            // 
            // booking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox6);
            this.Controls.Add(this.calender);
            this.Controls.Add(this.amount);
            this.Controls.Add(this.famnum);
            this.Controls.Add(this.adultnum);
            this.Controls.Add(this.childnum);
            this.Controls.Add(this.minusfam);
            this.Controls.Add(this.minusadult);
            this.Controls.Add(this.plusfam);
            this.Controls.Add(this.plusadult);
            this.Controls.Add(this.minuschild);
            this.Controls.Add(this.pluschild);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.purchase);
            this.Controls.Add(this.buttonback);
            this.Controls.Add(this.pictureBox1);
            this.Name = "booking";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "booking";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonback;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button purchase;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button pluschild;
        private System.Windows.Forms.Button minuschild;
        private System.Windows.Forms.Button plusadult;
        private System.Windows.Forms.Button plusfam;
        private System.Windows.Forms.Button minusadult;
        private System.Windows.Forms.Button minusfam;
        private System.Windows.Forms.Label childnum;
        private System.Windows.Forms.Label adultnum;
        private System.Windows.Forms.Label famnum;
        private System.Windows.Forms.Label amount;
        private System.Windows.Forms.MonthCalendar calender;
        private System.Windows.Forms.PictureBox pictureBox6;
    }
}