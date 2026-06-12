using QuanLyPhongKham.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyPhongKham.DAL.Repositories
{
    public interface IBacSiRepository
    {
        IEnumerable<BacSi> GetAll();
        BacSi GetById(int id);
        void Add(BacSi bacSi);
        void Update(BacSi bacSi);
        void Delete(int id);
    }
}
