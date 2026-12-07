using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using PlatoAIAssistantCore;
using System.Data;

namespace PlatoAIAssistantAspNetWeb.Pages
{
	public class IndexModel : PageModel
	{
		private readonly PlatoHostDispatcher _plato;
		private readonly IPlatoProvider _provider;

		public static bool LibraryMode = true;
		public static bool FilesMode = true;


		public IndexModel(
			PlatoHostDispatcher plato,
			IPlatoProvider provider)
		{
			_plato = plato;
			_provider = provider;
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
			// For display, the table name without the owner prefix is used.
			dt.TableName = "Contoso";

			SqlDataAdapter a = new SqlDataAdapter(cmd);
			a.Fill(dt);
			return dt;
		}

		public async Task<IActionResult>
			OnPostExecuteRemotePromptAsync()
		{
			string prompt =
				Request.Query["prompt"].ToString();


			if (String.IsNullOrWhiteSpace(prompt))
				return new OkResult();

			string ownerId =
				await _provider.GetOwnerIdAsync(
					HttpContext);

			await _plato.SendRemotePromptAsync(
				ownerId,
				"Dynamic Tab",
				prompt,
				"gpt-5.6",
				"Low",
				"Both",
				false);

			return new JsonResult(new
			{
				success = true,
				message = "Handler reached",
				prompt = prompt
			});
		}

		public async Task<IActionResult> OnPostToggleLibraryAsync()
		{
			await _plato.SetLibraryVisibility(!LibraryMode);
			LibraryMode = !LibraryMode;
			return new OkResult();
		}

		public async Task<IActionResult> OnPostToggleFilesAsync()
		{
			await _plato.SetFilesVisibility(!FilesMode);
			FilesMode = !FilesMode;
			return new OkResult();
		}



		public async Task<IActionResult> OnPostGetDataSetAsync()
		{
			DataTable dt = GetContosoDataTable();

			string ownerId = await _provider.GetOwnerIdAsync(HttpContext);

			await _plato.SendDataTableAsync(dt, ownerId, true, false, -1, 100, 2);

			return new OkResult();
		}
	}
}
