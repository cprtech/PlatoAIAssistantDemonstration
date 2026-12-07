
using Microsoft.Data.SqlClient;
using Plato.QueryEngine.Analysis;
using Plato.QueryEngine.Execution;
using PlatoAIAssistant;
using PlatoAIAssistantCore;
using System.Data;


namespace PlatoAssistantWinForms
{
	public partial class BrowserForm : Form
	{
		public PlatoAIAssistantControl pcw;

		public static PlatoProvider platoProvider = new PlatoProvider();
		public static PlatoHostEvents platoHostEvents = new PlatoHostEvents();
		public static PlatoHostDispatcher? platoHostDispatcher = null;

		public static bool LibraryVisibility = true;
		public static bool FilesVisibility = true;

		Image asstImg;
		Image userImg;

		string openAIApiKey = ""; // The ai project key, be it OpenAI, Azure OpenAI, or Grok
								  // This demo assument an OpenAI key is used, but the code can be modified to use Azure OpenAI or Grok.

		// THe following assumes a Database named PlatoConversations that will store the Assistant conversation data
		// Note MultipleActiveResultSets=True is required for the SqlConnection to work with PlatoAssistant
		// See PlatoComversations.sql for the SQL script to create the necessary tables.
		SqlConnection conversationSqlConnection =
			new SqlConnection("Server=;Database=PlatoConversations;MultipleActiveResultSets=True");

		public string OwnerId = "4C1FE81D-5436-4CDC-BC37-102D260AFBD1"; // User asigned Guid
		bool headless = false;

		public static BrowserForm? MainForm;

		public BrowserForm()
		{
			InitializeComponent();

			MainForm = this;

			this.WindowState = FormWindowState.Maximized;

			// Open the database used for persistent conversation storage
			conversationSqlConnection.Open();

			pcw = new PlatoAIAssistantControl("Plato", OwnerId, OwnerId, openAIApiKey,
				null,
				conversationSqlConnection,
				// "https://[prefix]].openai.azure.com/" // if using Azure
				"https://api.openai.com/v1/" 
														  //"http[s]://api.x.ai/" // use Grok
				, platoProvider, platoHostEvents);

			if (headless)
			{
				// Prompts would be sent via the SendRemotePromptAsync method,
				// and answers would be received via the AnswerReceived event.
				pcw.CreateControl();
			}
			else
			{
				pcw.Dock = DockStyle.Fill;
				this.Controls.Add(pcw);
				pcw.Show();
				pcw.BringToFront();
			}

			// If using custom avatars
			asstImg = Image.FromFile("C:\\temp\\assistant.png");
			userImg = Image.FromFile("C:\\temp\\user.png");

			this.FormClosing += BrowserForm_FormClosing;

		}

		private void BrowserForm_FormClosing(object? sender, FormClosingEventArgs e)
		{
			pcw.DisposeClient();
		}

		public sealed class PlatoHostEvents : IPlatoHostEvents
		{
			public async Task DomLoaded(string ownerId, PlatoHostDispatcher dispatcher)
			{

				platoHostDispatcher = dispatcher;

				return;
			}

			public Task FileUploadStatus(string fn, string msg)
			{
				MainForm?.lblUploadStatus.Text = fn + " Upload Status: " + msg;
				return Task.CompletedTask;

			}

			public Task PromptSubmitted(string ownerId, string prompt)
			{
				// You can handle the prompt submission here. For example, you can log the prompt
				// or perform any other actions before it is sent to the AI model.

				return Task.CompletedTask;
			}

			public Task AnswerReceived(string ownerId, string answer)
			{
				// You can handle the answer received from the AI model here. For example, you can log the answer
				// or perform any other actions with it. The answer will be the complete Html strwindow.hostFuncs.onPrompteamed answer.

				return Task.CompletedTask;
			}

			public async Task QueryAnalysisResultsReceived(QueryAnalysisResult results)
			{
				return;
			}

			public Task DatabaseQueryStarted(DatabaseQueryStartedEventArgs args)
			{
				return Task.CompletedTask;
			}

			public Task DatabaseQueryCompleted(DatabaseQueryCompletedEventArgs args)
			{
				return Task.CompletedTask;
			}

			public async Task DatabaseDataRetrieved(DatabaseDataRetrievedEventArgs args)
			{
				// If there was no aggregate in the query (it is many rows of unaggregated data
				// Upload it to the file library for analysis, otherwise just pass it through
				if (!args.SqlAnalysis.HasAggregate)
				{
					string ownerId = await platoProvider.GetOwnerIdAsync(new object());
					await BrowserForm.platoHostDispatcher!.SetToDataTable(args.Data, ownerId, true, true, -1, 200);

				}
				return;
			}
		}

		public sealed class PlatoProvider : IPlatoProvider
		{
			public async Task<string> GetAssistantAvatar(dynamic? context = null)
			{
				// Use the following to set a custom avatar for the assistant
				//string url = await platoHostDispatcher!.GetImageUrlAsync(asstImg, 32, 32);
				//return url;
				return "";
			}

			public Task<string> GetDefaultGreeting(dynamic? context = null)
			{
				// Use the following to set a custom greeting for the assistant
				//return Task.FromResult("A Winforms Company Branded Greeting");

				return Task.FromResult("");
			}

			public Task<string> GetModels(dynamic? context = null)
			{
				// The list of models that can be retrieved from the OpenAI API, Azure OpenAI API, or Grok API.
				// This is mandatory
				string models =	"gpt-5.6,gpt-5.5";
				return Task.FromResult(models);
			}

			public Task<string> GetImageModel(dynamic? context = null)
			{
				//string model = "gpt-image-2.5-sunburst";
				// return Task.FromResult(nodel)

				// Return empty to leave imaging to the ai
				return Task.FromResult("");
			}

			public Task<string> GetOwnerIdAsync(dynamic? context = null)
			{
				// Presumably get the id from the logging context, but for this demo we will just return 
				// our global value
				
				string ownerId = MainForm!.OwnerId;
				
				return Task.FromResult(ownerId);
			}

			public async Task<string> GetUserAvatar(dynamic? context = null)
			{
				// Use the following to set a custom avatar for the assistant
				//string url = await platoHostDispatcher!.GetImageUrlAsync(userImg, 32, 32);
				//return url;
				return "";
			}

			public async Task<string> GetUsernameAsync(dynamic? context = null)
			{
				string oid = await GetOwnerIdAsync(context);
				// Use oid as a lookup for the username
				return "PlatoUser";
			}
		}


		private async void btnSend_Click(object sender, EventArgs e)
		{
			if (!String.IsNullOrEmpty(txtPrompt.Text))
			{
				// Send a prompt to the assistant programmatically. This applies to UI and headless modes
				await platoHostDispatcher!.SendRemotePromptAsync(OwnerId, "Dynamic Tab", txtPrompt.Text, "gpt-5.6", "Low", "Both", false);
			}
		}

		public DataTable GetContosoDataTable()
		{
			// Fill in connection String specifics

			string connStr = "Server=;Database=ContosoRetailDW;";

			using SqlConnection conn = new SqlConnection(connStr);
			conn.Open();

			SqlCommand cmd = new SqlCommand("select * from FactSales", conn);

			DataTable dt = new DataTable();


			// This will be the name of the uploaded table in the OpenAI file system.
			// Naming convention is [OwnerID]-[TableName]-[?Index].zip
			// For display, the table name without the owner preix is used.
			dt.TableName = "Contoso";

			SqlDataAdapter a = new SqlDataAdapter(cmd);
			a.Fill(dt);
			return dt;
		}

		private async void btnRetrieveDataSet_Click(object sender, EventArgs e)
		{
			DataTable dt = GetContosoDataTable(); // Retrieve a DataTable from the database
			await platoHostDispatcher!.SendDataTableAsync(dt, OwnerId);
		}

		private async void btnLibrary_Click(object sender, EventArgs e)
		{
			await platoHostDispatcher!.SetLibraryVisibility(!LibraryVisibility);
			LibraryVisibility = !LibraryVisibility;
		}

		private async void btnFiles_Click(object sender, EventArgs e)
		{
			await platoHostDispatcher!.SetFilesVisibility(!FilesVisibility);
			FilesVisibility = !FilesVisibility;
		}

		private async void btnTLWidth_Click(object sender, EventArgs e)
		{
			string s = tbTLWidth.Text!.Trim();
			if (String.IsNullOrEmpty(s))
			{
				tbTLWidth.Text = "1100";
				return;
			}

			if (Int32.TryParse(s, out int width))
			{
				if (width < 700 || width > 1500)
				{
					tbTLWidth.Text = "1100";
					return;
				}

				await platoHostDispatcher!.SetTimelineMaxWidthAsync(width);
			}
		}
	}
}
