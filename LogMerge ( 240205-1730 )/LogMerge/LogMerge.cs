using ExcelDataReader;
using Microsoft.WindowsAPICodePack.Dialogs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LogMerge
{
	public partial class LogMerge : Form
	{
		#region class constants
		const string DEF_FILE_Path = @"C:\Users\suhunkim\Desktop\4Log";

		const string DEF_FILE_NAME = "csvLog.csv";
		#endregion

		#region class members
		public delegate void ReloadLabelText(Label label, string sText);

		private LogMergeManager m_logmergeManager;
		string m_FolderPath;
		List<string> m_FilePath;

		#endregion

		#region class properties

		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public LogMerge()
		{
			InitializeComponent();

			Initialize();
		}
		/// <summary>
		/// 
		/// </summary>
		private void Initialize()
		{
			m_bgWorker.DoWork += BackgroundWorking;
			m_bgWorker.RunWorkerCompleted += BackgroundCompleted;
			m_bgWorker.RunWorkerAsync();

			m_FilePath = new List<string>();
		}
		/// <summary>
		/// 
		/// </summary>
		private void BackgroundWorking(object sender, DoWorkEventArgs e)
		{
			StartMerge();
		}
		/// <summary>
		/// 
		/// </summary>
		private void BackgroundCompleted(object sender, RunWorkerCompletedEventArgs e)
		{
			//Completed
		}
		#endregion

		#region class private methods
		/// <summary>
		/// 
		/// </summary>
		private void CreateExcel(DataTable dt, string filename = DEF_FILE_NAME)
		{
			try
			{

				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "csv File|*.csv";

				if (CheckFileLocked(DEF_FILE_NAME))
				{
					//파일이 열려있음
					MessageBox.Show("File Opend", "Warning");
					return;
				}

				StreamWriter sw = new StreamWriter(DEF_FILE_NAME);

				StringBuilder sb = new StringBuilder();

				foreach (DataRow row in dt.Rows)
				{
					sb.Append(string.Format("{0},{1},{2},{3},{4},{5},{6},{7}\r\n", row[0], row[1], row[2], row[3], row[4], row[5], row[6], row[7]));
				}


				sw.Write(sb);
				sw.Close();

				string sNewFileName = DateTime.Now.ToString("yyyyMMdd_HHmmss");

				//선택 폴더와 같은 위치에 Excel파일 복사		//Config - option에서 Path 읽어오기
				File.Copy(DEF_FILE_NAME, string.Format("{0}\\..\\{1}{2}", m_FolderPath, sNewFileName, @".csv"));

			}
			catch (Exception ex)
			{

				throw;
			}
		}
		private static void WriteItem(TextWriter stream, object item, bool quoteall)
		{
			if (item == null)
				return;
			string s = item.ToString();
			if (quoteall || s.IndexOfAny("\",\x0A\x0D".ToCharArray()) > -1)
				stream.Write("\"" + s.Replace("\"", "\"\"") + "\"");
			else stream.Write(s); stream.Flush();
		}
		/// <summary>
		/// 
		/// </summary>
		private DataTable SortDataTable(DataTable dt)
		{
			return dt = dt.Select("", "Column0 ASC").CopyToDataTable<DataRow>();
		}
		/// <summary>
		/// 
		/// </summary>
		public bool CheckFileLocked(string filePath)
		{
			try
			{
				FileInfo file = new FileInfo(filePath);

				using (FileStream stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None))
				{
					stream.Close();
				}
				return false;
			}
			catch (IOException)
			{
				return true;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void StartMerge()
		{
			//progressBar1.Value = 0;
			if (m_FolderPath is null)
			{
				return;
			}

			Stopwatch t1 = new Stopwatch();
			t1.Start();

			//Stopwatch t2 = new Stopwatch();                           //Check Read Time
			//t2.Start();

			DataTable dt = new DataTable();
			dt = ReadCsv(); //dt = Readxlsx();

			//t2.Stop();														//Check Read Time
			//LabelCrossThread(label1, "Read Time:" + t2.Elapsed.ToString());

			if (dt is null)
			{
				return;
			}

			//t2.Reset();
			//t2.Start();
			dt = SortDataTable(dt);
			//t2.Stop();
			//LabelCrossThread(label2, "Sort Time:" + t2.Elapsed.ToString());

			//t2.Reset();
			//t2.Start();
			CreateExcel(dt);
			//t2.Stop();
			//LabelCrossThread(label3, "Create Time : " + t2.Elapsed.ToString());

			//t1.Stop();
			//LabelCrossThread(m_lbTime, "Time : " + t1.Elapsed.ToString());

			MessageBox.Show("Merge 완료.", "Progess Complete", MessageBoxButtons.OK);

			if (m_btnBgMerge.InvokeRequired)
			{
				this.Invoke(new MethodInvoker(delegate ()
				{
					m_btnBgMerge.Enabled = true;
				}));
			}
			else
			{
				m_btnBgMerge.Enabled = true;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		private void StartSort()
		{
			//if (m_FolderPath is null)
			//{
			//	return;
			//}


			Stopwatch t1 = new Stopwatch();
			t1.Start();

			DataTable dt = new DataTable();
			dt = ReadCsv(); //dt = Readxlsx();

			if (dt is null)
			{
				return;
			}

			Stopwatch t2 = new Stopwatch();
			t2.Start();
			//dt = SortDataTable(dt);

			//dt.DefaultView.Sort = "Column0";

			DataView dv = new DataView(dt);
			dv.Sort = "Column0 ASC";
			dt = dv.ToTable();

			t2.Stop();

			CreateExcel(dt);

			t1.Stop();
			var a = t1.Elapsed;
			MessageBox.Show("Sort 완료.", "Sort Complete", MessageBoxButtons.OK);

		}
		#endregion

		#region class public methods
		#endregion

		#region class event methods	
		private void OnFolderSelect(object sender, EventArgs e)
		{
			CommonOpenFileDialog Dialog = new CommonOpenFileDialog();
			Dialog.InitialDirectory = @"D:";
			Dialog.IsFolderPicker = true;

			if (Dialog.ShowDialog() == CommonFileDialogResult.Ok)
			{
				m_FilePath.Clear();
				m_listFile.Items.Clear();

				string sFolderName = Dialog.FileName;
				m_FolderPath = Dialog.FileName;

				DirectoryInfo di = new DirectoryInfo(sFolderName);

				foreach (FileInfo fi in di.GetFiles())
				{
					m_FilePath.Add(string.Format("{0}", fi.FullName));
					m_listFile.Items.Add(string.Format("{0}", Path.GetFileNameWithoutExtension(fi.FullName)));

				}


				m_lbFolderPath.Text = sFolderName;
			}

		}
		/// <summary>
		/// 
		/// </summary>
		private void OnFileOpen1(object sender, EventArgs e)
		{
			CommonOpenFileDialog Dialog = new CommonOpenFileDialog();
			Dialog.InitialDirectory = @"D:";
			//Dialog.IsFolderPicker = true;

			if (Dialog.ShowDialog() == CommonFileDialogResult.Ok)
			{
				string sFolderName = Dialog.FileName;
				DirectoryInfo di = new DirectoryInfo(sFolderName);

				m_FilePath.Add(di.FullName);
				m_listFile.Items.Add(string.Format("{0}", Path.GetFileNameWithoutExtension(di.FullName)));

			}

		}
		/// <summary>
		/// 
		/// </summary>
		private void OnFileOpen2(object sender, EventArgs e)
		{
			CommonOpenFileDialog Dialog = new CommonOpenFileDialog();
			Dialog.InitialDirectory = @"D:";
			//Dialog.IsFolderPicker = true;

			if (Dialog.ShowDialog() == CommonFileDialogResult.Ok)
			{
				string sFolderName = Dialog.FileName;
				DirectoryInfo di = new DirectoryInfo(sFolderName);

				m_FilePath.Add(di.FullName);
				m_listFile.Items.Add(string.Format("{0}", Path.GetFileNameWithoutExtension(di.FullName)));

			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void OnFileOpen3(object sender, EventArgs e)
		{
			CommonOpenFileDialog Dialog = new CommonOpenFileDialog();
			Dialog.InitialDirectory = @"D:";
			//Dialog.IsFolderPicker = true;

			if (Dialog.ShowDialog() == CommonFileDialogResult.Ok)
			{
				string sFolderName = Dialog.FileName;
				DirectoryInfo di = new DirectoryInfo(sFolderName);

				m_FilePath.Add(di.FullName);
				m_listFile.Items.Add(string.Format("{0}", Path.GetFileNameWithoutExtension(di.FullName)));

			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void OnFileOpen4(object sender, EventArgs e)
		{
			CommonOpenFileDialog Dialog = new CommonOpenFileDialog();
			Dialog.InitialDirectory = @"D:";
			//Dialog.IsFolderPicker = true;

			if (Dialog.ShowDialog() == CommonFileDialogResult.Ok)
			{
				string sFolderName = Dialog.FileName;
				DirectoryInfo di = new DirectoryInfo(sFolderName);

				m_FilePath.Add(di.FullName);
				m_listFile.Items.Add(string.Format("{0}", Path.GetFileNameWithoutExtension(di.FullName)));

			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void OnMergeClick(object sender, EventArgs e)
		{
			StartMerge();
		}
		/// <summary>
		/// 
		/// </summary>
		private void OnSortClick(object sender, EventArgs e)
		{
			StartSort();

		}
		/// <summary>
		/// 
		/// </summary>
		private void OnSort_2_Click(object sender, EventArgs e)
		{
			Stopwatch t1 = new Stopwatch();
			t1.Start();

			DataTable dt = new DataTable();

			var allLines = File.ReadAllLines(m_FilePath.FirstOrDefault());

			var header = allLines[0];
			var data = allLines.Skip(1);

			int currentYear = DateTime.Now.Year;

			var sorted = data
		 .Select(line =>
		 {
			 string timeStr = line.Split(',')[0]; // "0901_0541_34.175"

			 // DateTime으로 파싱
			 DateTime parsed = DateTime.ParseExact(
					 timeStr,
					 "MMdd_HHmm_ss.fff",
					 CultureInfo.InvariantCulture
			 );

			 // 연도 보정 (없으므로 현재 연도 사용)
			 parsed = new DateTime(currentYear, parsed.Month, parsed.Day,
														 parsed.Hour, parsed.Minute, parsed.Second, parsed.Millisecond);

			 return new { Original = line, Key = parsed };
		 })
		 .OrderBy(x => x.Key)
		 .Select(x => x.Original);

			File.WriteAllLines(@"D:\_Project\1.A3\SDC.A3.TFE\1호기\250901 Log 반출\20250901[Samsung_confidential]\AAA.csv", new[] { header }.Concat(sorted));

			t1.Stop();
			var a = t1.Elapsed;
			MessageBox.Show("Sort 완료.", "Sort Complete", MessageBoxButtons.OK);

		}

		/// <summary>
		/// 
		/// </summary>
		private void OnBackMergeClick(object sender, EventArgs e)
		{
			try
			{
				m_btnBgMerge.Enabled = false;
				m_bgWorker.RunWorkerAsync();
			}
			catch (Exception)
			{

				throw;
			}

		}
		/// <summary>
		/// 
		/// </summary>
		private DataTable ReadCsv()
		{
			try
			{

				// #1 ReadAllLines && DataTable Row Add - 빠른 방법 (ReadLine 보다 2배 가량 빠른 속도)
				DataTable dt = new DataTable();


				//for (int i = 0; i < 200; i++)
				for (int i = 0; i < 10; i++)
				{
					dt.Columns.Add(string.Format("Column{0}", i));
				}

				foreach (string filename in m_FilePath)
				{
					foreach (string line in File.ReadAllLines(filename))
					{
						string[] parts = line.Split(',');
						//if (dt.Rows.Count == 0)
						//{
						//	for (int i = 0; i < parts.Length; i++)
						//	{
						//		dt.Columns.Add(string.Format("Column{0}", i));
						//	}
						//}
						//240705 shkim 파일 용량따라 oom 발생 가능.. 용량제한 or 클리어필요		System.OutOfMemoryException
						//dt.Rows.Add(new object[] { parts[0], parts[1], parts[2], parts[3], parts[4], parts[5], parts[6], parts[7], });
						//for (int i = 0; i < parts.Length; i++)
						{
							//dt.Rows.Add(new object[] { parts[i] });
							dt.Rows.Add(parts);
						}


					}
				}
				return dt;

			}
			catch (Exception ex)
			{

				throw;
			}

		}
		/// <summary>
		/// 
		/// </summary>
		private DataTable Readxlsx()
		{
			DataTable dt = new DataTable();
			foreach (var filename in m_FilePath)
			{

				using (var stream = File.Open(filename, FileMode.Open, FileAccess.Read))
				{

					using (var reader = ExcelReaderFactory.CreateReader(stream))
					{

						var result = reader.AsDataSet(new ExcelDataSetConfiguration()
						{
							ConfigureDataTable = (tablereader) => new ExcelDataTableConfiguration()
							{
								UseHeaderRow = false,
							}

						});

						dt.Merge(result.Tables[0]);
					}
				}
			}
			return dt;
		}
		#endregion

		#region class utility methods
		private void LabelCrossThread(Label label, string sText)
		{
			if (label.InvokeRequired)
			{
				ReloadLabelText reload = new ReloadLabelText(LabelCrossThread);
				label.Invoke(reload, new object[] { label, sText });
			}
			else
			{
				label.Text = sText;
			}
		}
		#endregion

		private void BackgroundTest(object sender, EventArgs e)
		{
			if (Convert.ToInt32(button1.Text) > 100)
				button1.Text = "0";
			else
				button1.Text = (Convert.ToInt32(button1.Text) + 1).ToString();
		}

	}
}
