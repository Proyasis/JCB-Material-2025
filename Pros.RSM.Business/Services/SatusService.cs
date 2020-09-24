using Pros.RSM.Business.Interfaces;
using Pros.RSM.Business.Models.ViewModels;
using System.Linq;
using Pros.RSM.Data.DBContext;
using System;
using System.Collections.Generic;

namespace Pros.RSM.Business.Services
{
    public class StatusService : IStatusService
    {
        private RSMContext dbContext;

        public StatusService(RSMContext objDB)
        {
            this.dbContext = objDB;
        }

        public List<StatusModel> GetAllSatuses()
        {
            try
            {
                var lstStatus = dbContext.Status
                        .Select(row => new StatusModel
                        {
                            RowKey = row.RowKey,
                            StatusName = row.StatusName,
                            IsActive = row.IsActive
                        }).ToList();

                return lstStatus;
            }
            catch (Exception ex)
            {
                return new List<StatusModel>();
            }
        }

        public List<StatusModel> GetActiveSatuses()
        {
            try
            {
                var lstStatus = dbContext.Status
                        .Select(row => new StatusModel
                        {
                            RowKey = row.RowKey,
                            StatusName = row.StatusName,
                            IsActive = row.IsActive
                        }).ToList();

                return lstStatus;
            }
            catch (Exception ex)
            {
                return new List<StatusModel>();
            }
        }
    }
}
