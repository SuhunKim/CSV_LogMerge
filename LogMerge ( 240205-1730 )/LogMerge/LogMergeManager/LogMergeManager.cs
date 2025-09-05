using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace LogMerge
{
	class LogMergeManager
	{
		#region class constants
		const string DEF_FILE_NAME = "csvLog.csv";

		#endregion

		#region class members
		string m_FolderPath;
		List<string> m_FilePath;
		BackgroundWorker m_bgWorker;
		#endregion

		#region class properties


		#endregion

		#region class initialize
		public LogMergeManager()
		{
			Initialize();
		}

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

		#endregion

		#region class private methods
		/// <summary>
		/// 
		/// </summary>
		private void StartMerge()
		{
			if (m_FolderPath is null)
			{
				return;
			}


			DataTable dt = new DataTable();
			dt = ReadCsv();


			if (dt is null)
			{
				return;
			}

			dt = SortDataTable(dt);
			CreateExcel(dt);


			MessageBox.Show("Merge 완료.", "Progess Complete", MessageBoxButtons.OK);
		}
		/// <summary>
		/// 
		/// </summary>
		private void CreateExcel(DataTable dt)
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

				//속도 개선 시도 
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
		private DataTable ReadCsv()
		{
			// #1 ReadAllLines && DataTable Row Add - 빠른 방법 (ReadLine 보다 2배 가량 빠른 속도)
			DataTable dt = new DataTable();

			for (int i = 0; i < 8; i++)
			{
				dt.Columns.Add(string.Format("Column{0}", i));
			}

			foreach (var filename in m_FilePath)
			{
				foreach (var line in File.ReadAllLines(filename))
				{
					var parts = line.Split(',');

					dt.Rows.Add(new object[] { parts[0], parts[1], parts[2], parts[3], parts[4], parts[5], parts[6], parts[7], });
				}
			}
			return dt;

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

		#region class public methods
		#endregion

		#region class event methods	
		#endregion

		#region class utility methods	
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


	}
}
