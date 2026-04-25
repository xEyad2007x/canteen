using Canteen.Interfaces;
using Canteen.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.VisualBasic;

namespace Canteen.Reposs
{
    public class Userrepo:IUser
    {
        private readonly Context data;
        public Userrepo(Context d) { this.data = d; }

        public void Add(User user)
        {
            data.Users.Add(user);
            data.SaveChanges();
        }

        public void Delete(User user)
        {
            data.Users.Remove(user);
            data.SaveChanges();
        }

        public List<User> GetAll()
        {
            return data.Users.ToList(); 
        }

        public User GetId(int id)
        {
            return data.Users.FirstOrDefault(a => a.UserId == id);
        }

        public void Update(User user)
        {
           data.Users.Update(user);
            data.SaveChanges();
        }
        public List<User> search(string name) 
        {
            var query = data.Users
                .AsQueryable();

            if (!string.IsNullOrEmpty(name)) 
            {

                query = query.Where(a => a.UserName.Equals(name));
            
            }

            return query.ToList();
        }
    }
}
