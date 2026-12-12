using Interview.Entities;

namespace Interview.Repos
{
    public interface IMemberRepo
    {

        IEnumerable<Member> GetAll();

        Member GetById(int id);

        void Add(Member member);

        void Update(Member member);

        void Delete(int id);

        void Save();
    }
}
