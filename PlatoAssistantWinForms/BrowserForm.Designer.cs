namespace PlatoAssistantWinForms
{
	partial class BrowserForm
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
			panel1 = new Panel();
			label2 = new Label();
			btnTLWidth = new Button();
			tbTLWidth = new TextBox();
			btnFiles = new Button();
			btnLibrary = new Button();
			lblUploadStatus = new Label();
			btnRetrieveDataSet = new Button();
			btnSend = new Button();
			txtPrompt = new TextBox();
			label1 = new Label();
			panel1.SuspendLayout();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.Controls.Add(label2);
			panel1.Controls.Add(btnTLWidth);
			panel1.Controls.Add(tbTLWidth);
			panel1.Controls.Add(btnFiles);
			panel1.Controls.Add(btnLibrary);
			panel1.Controls.Add(lblUploadStatus);
			panel1.Controls.Add(btnRetrieveDataSet);
			panel1.Controls.Add(btnSend);
			panel1.Controls.Add(txtPrompt);
			panel1.Controls.Add(label1);
			panel1.Dock = DockStyle.Top;
			panel1.Location = new Point(0, 0);
			panel1.Margin = new Padding(2);
			panel1.Name = "panel1";
			panel1.Size = new Size(864, 102);
			panel1.TabIndex = 0;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(201, 20);
			label2.Name = "label2";
			label2.Size = new Size(111, 15);
			label2.TabIndex = 14;
			label2.Text = "Timeline Width (px)";
			// 
			// btnTLWidth
			// 
			btnTLWidth.Location = new Point(375, 16);
			btnTLWidth.Name = "btnTLWidth";
			btnTLWidth.Size = new Size(53, 23);
			btnTLWidth.TabIndex = 13;
			btnTLWidth.Text = "Submit";
			btnTLWidth.UseVisualStyleBackColor = true;
			btnTLWidth.Click += btnTLWidth_Click;
			// 
			// tbTLWidth
			// 
			tbTLWidth.Location = new Point(327, 17);
			tbTLWidth.Name = "tbTLWidth";
			tbTLWidth.Size = new Size(42, 23);
			tbTLWidth.TabIndex = 12;
			tbTLWidth.Text = "1100";
			// 
			// btnFiles
			// 
			btnFiles.Location = new Point(105, 38);
			btnFiles.Name = "btnFiles";
			btnFiles.Size = new Size(75, 23);
			btnFiles.TabIndex = 11;
			btnFiles.Text = "Files";
			btnFiles.UseVisualStyleBackColor = true;
			btnFiles.Click += btnFiles_Click;
			// 
			// btnLibrary
			// 
			btnLibrary.Location = new Point(24, 38);
			btnLibrary.Name = "btnLibrary";
			btnLibrary.Size = new Size(75, 23);
			btnLibrary.TabIndex = 10;
			btnLibrary.Text = "Library";
			btnLibrary.UseVisualStyleBackColor = true;
			btnLibrary.Click += btnLibrary_Click;
			// 
			// lblUploadStatus
			// 
			lblUploadStatus.AutoSize = true;
			lblUploadStatus.Location = new Point(24, 74);
			lblUploadStatus.Name = "lblUploadStatus";
			lblUploadStatus.Size = new Size(83, 15);
			lblUploadStatus.TabIndex = 9;
			lblUploadStatus.Text = "Upload Status:";
			// 
			// btnRetrieveDataSet
			// 
			btnRetrieveDataSet.Location = new Point(19, 12);
			btnRetrieveDataSet.Name = "btnRetrieveDataSet";
			btnRetrieveDataSet.Size = new Size(162, 23);
			btnRetrieveDataSet.TabIndex = 8;
			btnRetrieveDataSet.Text = "Retrieve Data";
			btnRetrieveDataSet.UseVisualStyleBackColor = true;
			btnRetrieveDataSet.Click += btnRetrieveDataSet_Click;
			// 
			// btnSend
			// 
			btnSend.Location = new Point(723, 46);
			btnSend.Name = "btnSend";
			btnSend.Size = new Size(75, 23);
			btnSend.TabIndex = 7;
			btnSend.Text = "Send";
			btnSend.UseVisualStyleBackColor = true;
			btnSend.Click += btnSend_Click;
			// 
			// txtPrompt
			// 
			txtPrompt.Location = new Point(327, 46);
			txtPrompt.Name = "txtPrompt";
			txtPrompt.Size = new Size(390, 23);
			txtPrompt.TabIndex = 6;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(201, 50);
			label1.Name = "label1";
			label1.Size = new Size(120, 15);
			label1.TabIndex = 5;
			label1.Text = "Send Remote Prompt";
			// 
			// BrowserForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(864, 519);
			Controls.Add(panel1);
			Margin = new Padding(2);
			Name = "BrowserForm";
			Text = "Plato Assistant Demonstration Application";
			panel1.ResumeLayout(false);
			panel1.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private Panel panel1;
		private Button btnSend;
		private TextBox txtPrompt;
		private Label label1;
		private Button btnRetrieveDataSet;
		private Label lblUploadStatus;
		private Button btnFiles;
		private Button btnLibrary;
		private Label label2;
		private Button btnTLWidth;
		private TextBox tbTLWidth;
	}
}
