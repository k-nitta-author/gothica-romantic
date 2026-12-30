namespace Okkult.Entity
{
    public interface IBreakable
    {

        public int durability { get; set; }
        void Break();
    }
}