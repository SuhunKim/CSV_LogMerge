
namespace LogMerge
{
	partial class LogMerge
	{
		/// <summary>
		/// 필수 디자이너 변수입니다.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// 사용 중인 모든 리소스를 정리합니다.
		/// </summary>
		/// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form 디자이너에서 생성한 코드

		/// <summary>
		/// 디자이너 지원에 필요한 메서드입니다. 
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
		/// </summary>
		private void InitializeComponent()
		{
			this.m_btnFile1 = new System.Windows.Forms.Button();
			this.m_btnFile2 = new System.Windows.Forms.Button();
			this.m_btnFile3 = new System.Windows.Forms.Button();
			this.m_btnFile4 = new System.Windows.Forms.Button();
			this.m_btn_Merge = new System.Windows.Forms.Button();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.m_lbTime = new System.Windows.Forms.Label();
			this.m_btnFolder = new System.Windows.Forms.Button();
			this.m_lbFolderPath = new System.Windows.Forms.Label();
			this.m_listFile = new System.Windows.Forms.ListBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.m_bgWorker = new System.ComponentModel.BackgroundWorker();
			this.progressBar1 = new System.Windows.Forms.ProgressBar();
			this.m_lbProgress = new System.Windows.Forms.Label();
			this.m_btnBgMerge = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.m_btn_Sort = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// m_btnFile1
			// 
			this.m_btnFile1.Location = new System.Drawing.Point(327, 72);
			this.m_btnFile1.Name = "m_btnFile1";
			this.m_btnFile1.Size = new System.Drawing.Size(75, 21);
			this.m_btnFile1.TabIndex = 4;
			this.m_btnFile1.Text = "File 1";
			this.m_btnFile1.UseVisualStyleBackColor = true;
			this.m_btnFile1.Click += new System.EventHandler(this.OnFileOpen1);
			// 
			// m_btnFile2
			// 
			this.m_btnFile2.Location = new System.Drawing.Point(327, 99);
			this.m_btnFile2.Name = "m_btnFile2";
			this.m_btnFile2.Size = new System.Drawing.Size(75, 21);
			this.m_btnFile2.TabIndex = 4;
			this.m_btnFile2.Text = "File 2";
			this.m_btnFile2.UseVisualStyleBackColor = true;
			this.m_btnFile2.Click += new System.EventHandler(this.OnFileOpen2);
			// 
			// m_btnFile3
			// 
			this.m_btnFile3.Location = new System.Drawing.Point(327, 126);
			this.m_btnFile3.Name = "m_btnFile3";
			this.m_btnFile3.Size = new System.Drawing.Size(75, 21);
			this.m_btnFile3.TabIndex = 4;
			this.m_btnFile3.Text = "File 3";
			this.m_btnFile3.UseVisualStyleBackColor = true;
			this.m_btnFile3.Click += new System.EventHandler(this.OnFileOpen3);
			// 
			// m_btnFile4
			// 
			this.m_btnFile4.Location = new System.Drawing.Point(327, 153);
			this.m_btnFile4.Name = "m_btnFile4";
			this.m_btnFile4.Size = new System.Drawing.Size(75, 21);
			this.m_btnFile4.TabIndex = 4;
			this.m_btnFile4.Text = "File 4";
			this.m_btnFile4.UseVisualStyleBackColor = true;
			this.m_btnFile4.Click += new System.EventHandler(this.OnFileOpen4);
			// 
			// m_btn_Merge
			// 
			this.m_btn_Merge.Location = new System.Drawing.Point(32, 213);
			this.m_btn_Merge.Name = "m_btn_Merge";
			this.m_btn_Merge.Size = new System.Drawing.Size(75, 21);
			this.m_btn_Merge.TabIndex = 4;
			this.m_btn_Merge.Text = "Merge";
			this.m_btn_Merge.UseVisualStyleBackColor = true;
			this.m_btn_Merge.Click += new System.EventHandler(this.OnMergeClick);
			// 
			// openFileDialog1
			// 
			this.openFileDialog1.FileName = "openFileDialog1";
			// 
			// m_lbTime
			// 
			this.m_lbTime.AutoSize = true;
			this.m_lbTime.Location = new System.Drawing.Point(113, 217);
			this.m_lbTime.Name = "m_lbTime";
			this.m_lbTime.Size = new System.Drawing.Size(46, 12);
			this.m_lbTime.TabIndex = 6;
			this.m_lbTime.Text = "Time : ";
			// 
			// m_btnFolder
			// 
			this.m_btnFolder.Location = new System.Drawing.Point(327, 43);
			this.m_btnFolder.Name = "m_btnFolder";
			this.m_btnFolder.Size = new System.Drawing.Size(153, 23);
			this.m_btnFolder.TabIndex = 7;
			this.m_btnFolder.Text = "Select Folder";
			this.m_btnFolder.UseVisualStyleBackColor = true;
			this.m_btnFolder.Click += new System.EventHandler(this.OnFolderSelect);
			// 
			// m_lbFolderPath
			// 
			this.m_lbFolderPath.AutoSize = true;
			this.m_lbFolderPath.Location = new System.Drawing.Point(30, 43);
			this.m_lbFolderPath.Name = "m_lbFolderPath";
			this.m_lbFolderPath.Size = new System.Drawing.Size(82, 12);
			this.m_lbFolderPath.TabIndex = 8;
			this.m_lbFolderPath.Text = "m_FolderPath";
			// 
			// m_listFile
			// 
			this.m_listFile.FormattingEnabled = true;
			this.m_listFile.ItemHeight = 12;
			this.m_listFile.Location = new System.Drawing.Point(32, 74);
			this.m_listFile.Name = "m_listFile";
			this.m_listFile.Size = new System.Drawing.Size(280, 100);
			this.m_listFile.TabIndex = 10;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(30, 311);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(79, 12);
			this.label1.TabIndex = 11;
			this.label1.Text = "Read Time : ";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(30, 332);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(72, 12);
			this.label2.TabIndex = 11;
			this.label2.Text = "Sort Time : ";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(30, 356);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(87, 12);
			this.label3.TabIndex = 11;
			this.label3.Text = "Create Time : ";
			// 
			// m_bgWorker
			// 
			this.m_bgWorker.WorkerReportsProgress = true;
			this.m_bgWorker.WorkerSupportsCancellation = true;
			// 
			// progressBar1
			// 
			this.progressBar1.Location = new System.Drawing.Point(104, 374);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new System.Drawing.Size(208, 23);
			this.progressBar1.TabIndex = 12;
			// 
			// m_lbProgress
			// 
			this.m_lbProgress.AutoSize = true;
			this.m_lbProgress.Location = new System.Drawing.Point(30, 380);
			this.m_lbProgress.Name = "m_lbProgress";
			this.m_lbProgress.Size = new System.Drawing.Size(68, 12);
			this.m_lbProgress.TabIndex = 13;
			this.m_lbProgress.Text = "Progress : ";
			// 
			// m_btnBgMerge
			// 
			this.m_btnBgMerge.Location = new System.Drawing.Point(327, 213);
			this.m_btnBgMerge.Name = "m_btnBgMerge";
			this.m_btnBgMerge.Size = new System.Drawing.Size(153, 21);
			this.m_btnBgMerge.TabIndex = 4;
			this.m_btnBgMerge.Text = "BackGround Merge";
			this.m_btnBgMerge.UseVisualStyleBackColor = true;
			this.m_btnBgMerge.Click += new System.EventHandler(this.OnBackMergeClick);
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(327, 244);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 14;
			this.button1.Text = "0";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.BackgroundTest);
			// 
			// m_btn_Sort
			// 
			this.m_btn_Sort.Location = new System.Drawing.Point(32, 246);
			this.m_btn_Sort.Name = "m_btn_Sort";
			this.m_btn_Sort.Size = new System.Drawing.Size(75, 21);
			this.m_btn_Sort.TabIndex = 4;
			this.m_btn_Sort.Text = "Sort";
			this.m_btn_Sort.UseVisualStyleBackColor = true;
			this.m_btn_Sort.Click += new System.EventHandler(this.OnSortClick);
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(113, 246);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(75, 21);
			this.button2.TabIndex = 4;
			this.button2.Text = "Sort_2";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.OnSort_2_Click);
			// 
			// LogMerge
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(492, 450);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.m_lbProgress);
			this.Controls.Add(this.progressBar1);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.m_listFile);
			this.Controls.Add(this.m_lbFolderPath);
			this.Controls.Add(this.m_btnFolder);
			this.Controls.Add(this.m_lbTime);
			this.Controls.Add(this.m_btnBgMerge);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.m_btn_Sort);
			this.Controls.Add(this.m_btn_Merge);
			this.Controls.Add(this.m_btnFile4);
			this.Controls.Add(this.m_btnFile3);
			this.Controls.Add(this.m_btnFile2);
			this.Controls.Add(this.m_btnFile1);
			this.Name = "LogMerge";
			this.Text = "LogMerge";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Button m_btnFile1;
		private System.Windows.Forms.Button m_btnFile2;
		private System.Windows.Forms.Button m_btnFile3;
		private System.Windows.Forms.Button m_btnFile4;
		private System.Windows.Forms.Button m_btn_Merge;
		private System.Windows.Forms.OpenFileDialog openFileDialog1;
		private System.Windows.Forms.Label m_lbTime;
		private System.Windows.Forms.Button m_btnFolder;
		private System.Windows.Forms.Label m_lbFolderPath;
		private System.Windows.Forms.ListBox m_listFile;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.ComponentModel.BackgroundWorker m_bgWorker;
		private System.Windows.Forms.ProgressBar progressBar1;
		private System.Windows.Forms.Label m_lbProgress;
		private System.Windows.Forms.Button m_btnBgMerge;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button m_btn_Sort;
		private System.Windows.Forms.Button button2;
	}
}

