using Interview.DBContext;
using Interview.Entities;

namespace Interview.Repos
{
    public class MemberRepo : IMemberRepo
    {

        private readonly MemberDBContext _context;

        public MemberRepo(MemberDBContext context)
        {
            _context = context;
        }

        public IEnumerable<Member> GetAll()
        {
            return _context.Members.ToList();
        }

        public Member GetById(int id)
        {
            return _context.Members.Find(id);
        }

        public void Add(Member member)
        {
            _context.Members.Add(member);
        }

        public void Update(Member member)
        {
            _context.Members.Update(member);
        }

        public void Delete(int id)
        {
            var member = GetById(id);

            if (member != null)
                _context.Members.Remove(member);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

    }
}

