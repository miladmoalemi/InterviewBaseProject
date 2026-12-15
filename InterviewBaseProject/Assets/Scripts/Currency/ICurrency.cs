namespace Currency
{
    public interface ICurrency
    {

        void Add(int amount);

        bool Spend(int amount);

        int GetBalance();
    }
}
