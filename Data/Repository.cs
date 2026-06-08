namespace TaskManager.Data
{
    public interface IRepository
    {
        bool SaveChanges();
        void AddEntity<T>(T entity);
        void RemoveEntity<T>(T entity);
    }
    public class Repository : IRepository
    {
        private readonly DataContextEF _context;
        public Repository(DataContextEF context)
        {
            _context = context;
        }
        public bool SaveChanges()
        {
            return _context.SaveChanges() > 0;
        }
        public void AddEntity<T>(T entity)
        {
            if (entity != null)
            {
                _context.Add(entity);
            }
        }
        public void RemoveEntity<T>(T entity)
        {
            if (entity != null)
            {
                _context.Remove(entity);
            }
        }
    }
}