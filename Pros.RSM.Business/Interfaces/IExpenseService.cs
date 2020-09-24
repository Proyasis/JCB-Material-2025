using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IExpenseService
    {
        ExpenseModel CreateExpense(ExpenseModel model);
        ExpenseModel UpdateExpense(ExpenseModel model);
        List<ExpenseModel> GetAllExpense(ExpenseModel model);
        List<ExpenseModel> GetSelectedExpenses(byte expenseTypeKey);
        ExpenseModel GetExpenseById(long? id);
        ExpenseModel DeleteExpense(ExpenseModel model);
        ExpenseModel CheckExpenseNameExists(ExpenseModel model);
        ExpenseTypeModel GetExpenseTypeDetailById(byte id);
    }
}
