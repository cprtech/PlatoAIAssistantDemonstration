using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Plato.AI.Assistant;
using Plato.QueryEngine.Analysis;
using Plato.QueryEngine.Execution;
using PlatoAIAssistantCore;
using static Plato.AI.Assistant.PlatoWebEndpoints;

namespace PlatoAIAssistantAspNetWeb;

public class Program
{

	public static PlatoProvider platoProvider = new PlatoProvider();
	public static PlatoHostEvents platoEvents = new PlatoHostEvents();
	public static PlatoHostDispatcher? dispatcher = null;
	public static IHubContext<PlatoClientHub>? platoHub = null;

	public static Stream? asstImg = null;
	public static Stream? userImg = null;

	public static string endpoint = "https://api.openai.com/v1/";

	public static void Main(string[] args)
	{
		string openAIApiKey = ""; // The ai project key, be it OpenAI, Azure OpenAI, or Grok
								  // This demo assument an OpenAI key is used, but the code can be modified to use Azure OpenAI or Grok.

		// The following assumes a Database named PlatoConversations that will store the Assistant conversation data
		// See PlatoComversations.sql for the SQL script to create the necessary tables.
		// Note MultipleActiveResultSets=True is required for the SqlConnection to work with PlatoAssistant

		SqlConnection conversationSqlConnection =
			new SqlConnection("Server=;Database=PlatoConversations;MultipleActiveResultSets=True");

		string AppName = "plato";

		// If using custom assistant and user avatars
		//asstImg = File.OpenRead("C:\\temp\\assistant.png");
		//userImg = File.OpenRead("C:\\temp\\user.png");

		conversationSqlConnection.Open();

		ConversationApi capi =
			new ConversationApi(conversationSqlConnection);

		var builder =
			WebApplication.CreateBuilder(
				new WebApplicationOptions
				{
					Args = args,
					ContentRootPath = AppContext.BaseDirectory,
					WebRootPath = "wwwroot"
				});

		builder.Services.AddAntiforgery(options =>
		{
			options.Cookie.Name = builder.Environment.IsDevelopment()
				? "Plato.Dev.Antiforgery"
				: "Plato.IIS.Antiforgery";

			options.HeaderName = "RequestVerificationToken";
		});

		// Plato services
		builder.Services.AddPlatoAssistant(
			conversationSqlConnection,
			capi, platoProvider, platoEvents, AppName, openAIApiKey, endpoint);

		// Razor Pages
		builder.Services.AddRazorPages();

		var app =
			builder.Build();


		var dispatcherScope = app.Services.CreateScope();

		dispatcher =
			dispatcherScope.ServiceProvider
				.GetRequiredService<PlatoHostDispatcher>();

		platoHub =
			app.Services.GetRequiredService<IHubContext<PlatoClientHub>>();

		PlatoHostDispatcher.ExtractWebAssets(
		app.Environment.WebRootPath);

		if (!app.Environment.IsDevelopment())
		{
			app.UseExceptionHandler("/Error");
			app.UseHsts();
		}

		app.UseHttpsRedirection();

		app.UseStaticFiles();

		app.UseRouting();

		app.UseAuthorization();

		// Razor Pages
		app.MapRazorPages();

		// Plato API
		app.MapPlatoAssistant(
			openAIApiKey,
			endpoint,
			AppName);

		app.Run();
	}


	public sealed class PlatoHostEvents : IPlatoHostEvents
	{
		public Task DomLoaded(string ownerId, PlatoHostDispatcher dispatcher)
		{
			return Task.CompletedTask;
		}

		public async Task FileUploadStatus(string fn, string msg)
		{
			await platoHub!.Clients.All.SendAsync(
				"FileUploadStatus",
				fn,
				msg);

			return;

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
			// or perform any other actions with it. THe answer will be the complete Html streamed answer.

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
			var ctx = await dispatcher!.GetContextAsync();

			string ownerId = await platoProvider.GetOwnerIdAsync(ctx.HttpContext!);

			if (!args.SqlAnalysis.HasAggregate)
				await Program.dispatcher.SendDataTableAsync(args.Data, ownerId);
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

		public Task<string> GetModels(dynamic? context)
		{
			// THe list of models that can be retrieved from the OpenAI API, Azure OpenAI API, or Grok API.
			// This is mandatory
			string models = "gpt-5.6,gpt-5.5";
			return Task.FromResult(models);
		}

		public Task<string> GetImageModel(dynamic? context)
		{
			//string model = "gpt-image-2.5-sunburst";
			// return Task.FromResult(nodel)

			// Return empty to leave imaging to the ai
			return Task.FromResult(""); 
		}

		public Task<string> GetOwnerIdAsync(dynamic? context)
		{
			// This is a placeholder implementation. In a real application, you would retrieve the owner ID from the context or database.
			string ownerId = "4C1FE81D-5436-4CDC-BC37-102D260AFBD1";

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

}
