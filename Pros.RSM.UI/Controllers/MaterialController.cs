using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Pros.RSM.Business.Models.ViewModels;
using Pros.RSM.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Pros.RSM.UI.Controllers
{
    public class MaterialController : Controller
    {
        private readonly IVehicleTypeService _vehicleTypeService;
        private readonly string _connectionString;

        public MaterialController(IVehicleTypeService vehicleTypeService, IConfiguration configuration)
        {
            _vehicleTypeService = vehicleTypeService;
            _connectionString = configuration.GetConnectionString("RSMConnection");
        }
        [HttpGet]
        public JsonResult GetVehiclesByType(string vehicleTypeKey)
        {
            var vehicles = new List<SelectListItem>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = "SELECT RowKey, VehicleName FROM Vehicle WHERE VehicleTypeKey = @VehicleTypeKey";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@VehicleTypeKey", vehicleTypeKey);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            vehicles.Add(new SelectListItem
                            {
                                Value = reader["RowKey"].ToString(),
                                Text = reader["VehicleName"].ToString() // 👈 Ensure column is correct
                            });
                        }
                    }
                }
            }

            // 👇 For .NET Core 2.2 use new { } to avoid camelCase serialization issues
            return Json(vehicles.Select(v => new { value = v.Value, text = v.Text }));
        }

        public IActionResult UnitList()
        {
            var units = new List<UnitModel>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Id, UnitName, Active FROM Unit ORDER BY Id DESC";

                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        units.Add(new UnitModel
                        {
                            Id = reader.GetInt32(0),
                            UnitName = reader.GetString(1),
                            Active = reader.GetBoolean(2)
                        });
                    }
                }
            }

            return View(units);
        }

        // List page - fetch all material types with vehicle names joined
        public IActionResult MaterialList()
        {
            var materials = new List<MaterialTypeModel>();

            // Get all active loaded vehicle types
            var vehicleTypes = _vehicleTypeService
                .GetAllVehicleType("")
                .Where(v => v.VehicleCategory == "Loaded Vehicle" && v.IsActive)
                .ToDictionary(v => v.RowKey.ToString(), v => v.VehicleTypeName);

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var query = "SELECT Id, MaterialTypeName, Active, UnitName, VehicleIds FROM Material";
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var vehicleIds = reader["VehicleIds"] as string ?? "";
                        var vehicleNames = vehicleIds
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(id => vehicleTypes.ContainsKey(id) ? vehicleTypes[id] : "Unknown")
                            .ToList();

                        materials.Add(new MaterialTypeModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            MaterialTypeName = reader["MaterialTypeName"].ToString(),
                            Active = Convert.ToBoolean(reader["Active"]),
                            UnitName = reader["UnitName"]?.ToString(),
                            VehicleName = string.Join(", ", vehicleNames)
                        });
                    }
                }
            }

            return View(materials);
        }
        public IActionResult AddUnitEdit(int id)
        {
            UnitModel model = new UnitModel();

            if (id > 0)
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, UnitName, Active FROM Unit WHERE Id = @Id";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                model.Id = Convert.ToInt32(reader["Id"]);
                                model.UnitName = reader["UnitName"].ToString();
                                model.Active = Convert.ToBoolean(reader["Active"]);
                            }
                        }
                    }
                }
            }

            return PartialView("_AddUnitEdit", model);
        }

        [HttpPost]
public IActionResult SaveUnit(UnitModel model)
{
    if (!ModelState.IsValid)
        return Json(new { success = false, message = "Invalid input." });

    try
    {
        using (var conn = new SqlConnection(_connectionString))
        {
            conn.Open();

            string query;
            if (model.Id > 0) // Update
            {
                query = @"UPDATE Unit 
                          SET UnitName = @UnitName,
                              Active = @Active
                          WHERE Id = @Id";
            }
            else // Insert
            {
                query = @"INSERT INTO Unit (UnitName, Active) 
                          VALUES (@UnitName, @Active)";
            }

            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UnitName", (object)model.UnitName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Active", model.Active);

                if (model.Id > 0)
                    cmd.Parameters.AddWithValue("@Id", model.Id);

                cmd.ExecuteNonQuery();
            }
        }

        return Json(new { success = true });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
}
        


        // Partial view for Add/Edit form
        public IActionResult AddEdit(int id = 0)
{
    MaterialTypeModel model = new MaterialTypeModel();

    if (id > 0)
    {
        using (var conn = new SqlConnection(_connectionString))
        {
            conn.Open();
            var query = "SELECT Id, MaterialTypeName, Active, UnitName, VehicleIds, VehicleName FROM Material WHERE Id = @Id";

            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model.Id = id;
                        model.MaterialTypeName = reader["MaterialTypeName"].ToString();
                        model.Active = Convert.ToBoolean(reader["Active"]);
                        model.UnitName = reader["UnitName"]?.ToString();
                        model.VehicleIds = reader["VehicleIds"]?.ToString();
                        model.VehicleName = reader["VehicleName"]?.ToString();
                    }
                }
            }
        }
    }

    // 🔥 Fetch Unit list from Unit table
    List<SelectListItem> unitList = new List<SelectListItem>();
    using (var conn = new SqlConnection(_connectionString))
    {
        conn.Open();
        string unitQuery = "SELECT Id, UnitName FROM Unit WHERE Active = 1"; // only active units
        using (var cmd = new SqlCommand(unitQuery, conn))
        using (var reader = cmd.ExecuteReader())
        {
            unitList.Add(new SelectListItem { Text = "-- Select Unit --", Value = "" });
            while (reader.Read())
            {
                unitList.Add(new SelectListItem
                {
                    Text = reader["UnitName"].ToString(),
                    Value = reader["UnitName"].ToString(),
                    Selected = (reader["UnitName"].ToString() == model.UnitName) // pre-select on edit
                });
            }
        }
    }
    ViewBag.UnitList = unitList;

    // 🚛 Vehicle loading logic (same as your code)
    var loadedVehicles = _vehicleTypeService
        .GetAllVehicleType("")
        .Where(v => v.VehicleCategory == "Loaded Vehicle" && v.IsActive)
        .ToList();

    ViewBag.VehicleList = loadedVehicles;

    var selectedIds = string.IsNullOrEmpty(model.VehicleIds)
        ? new List<string>()
        : model.VehicleIds.Split(',').ToList();

    var selectedNames = string.IsNullOrEmpty(model.VehicleName)
        ? new List<string>()
        : model.VehicleName.Split(',').ToList();

    var selectedTypeIds = new List<string>();
    using (var conn = new SqlConnection(_connectionString))
    {
        conn.Open();
        foreach (var vid in selectedIds)
        {
            var q = "SELECT RowKey FROM VehicleType WHERE RowKey = @RowKey";
            using (var cmd = new SqlCommand(q, conn))
            {
                cmd.Parameters.AddWithValue("@RowKey", vid);
                var typeKey = cmd.ExecuteScalar()?.ToString();
                if (!string.IsNullOrEmpty(typeKey))
                    selectedTypeIds.Add(typeKey);
                else
                    selectedTypeIds.Add("");
            }
        }
    }

    ViewBag.SelectedVehicleIds = selectedIds;
    ViewBag.SelectedVehicleNames = selectedNames;
    ViewBag.SelectedVehicleTypeIds = selectedTypeIds;

    return PartialView("_AddEdit", model);
}


        // Save new or update existing
        [HttpPost]
        public IActionResult Save(MaterialTypeModel model, [FromForm] string[] SelectedVehicleIds)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid input." });

            try
            {
                string vehicleIds = null;
                string vehicleNames = null;

                if (SelectedVehicleIds != null && SelectedVehicleIds.Length > 0)
                {
                    using (var conn = new SqlConnection(_connectionString))
                    {
                        conn.Open();

                        // Only select vehicles that belong to a valid VehicleType
                        var query = @"SELECT vt.RowKey, v.VehicleName 
                              FROM Vehicle v
                              INNER JOIN VehicleType vt ON v.VehicleTypeKey = vt.RowKey
                              WHERE v.RowKey IN (" + string.Join(",", SelectedVehicleIds) + ")";

                        using (var cmd = new SqlCommand(query, conn))
                        using (var reader = cmd.ExecuteReader())
                        {
                            var ids = new List<string>();
                            var names = new List<string>();

                            while (reader.Read())
                            {
                                ids.Add(reader["RowKey"].ToString());
                                names.Add(reader["VehicleName"].ToString());
                            }

                            vehicleIds = string.Join(",", ids);
                            vehicleNames = string.Join(",", names);
                        }
                    }
                }

                // Save into Material table
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    string query;
                    if (model.Id > 0)
                    {
                        query = @"UPDATE Material 
                          SET MaterialTypeName = @MaterialTypeName,
                              Active = @Active,
                              UnitName = @UnitName,
                              VehicleIds = @VehicleIds,
                              VehicleName = @VehicleName
                          WHERE Id = @Id";
                    }
                    else
                    {
                        query = @"INSERT INTO Material (MaterialTypeName, Active, UnitName, VehicleIds, VehicleName) 
                          VALUES (@MaterialTypeName, @Active, @UnitName, @VehicleIds, @VehicleName)";
                    }

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaterialTypeName", model.MaterialTypeName);
                        cmd.Parameters.AddWithValue("@Active", model.Active);
                        cmd.Parameters.AddWithValue("@UnitName", (object)model.UnitName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@VehicleIds", (object)vehicleIds ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@VehicleName", (object)vehicleNames ?? DBNull.Value);

                        if (model.Id > 0)
                            cmd.Parameters.AddWithValue("@Id", model.Id);

                        cmd.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult DeleteUnit(int id)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    var query = "DELETE FROM Unit WHERE Id = @Id";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                            return Json(new { success = false, message = "Record not found." });
                    }
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Delete action
        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    var query = "DELETE FROM Material WHERE Id = @Id";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                            return Json(new { success = false, message = "Record not found." });
                    }
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
