using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.RepositoriesInterfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        //GetAll
        //GetById


        Task<T> GetAsync(int id);

        Task<IEnumerable<T?>> GetAllAsync();
    }
}
