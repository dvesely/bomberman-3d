//class HealthController
//{
//    public int health { get; private set; }

//    public HealthController(int health)
//    {
//        this.health = health;
//    }

//    public bool isDead()
//    {
//        return health <= 0;
//    }

//    public void TakeDamage(uint damage)
//    {
//        if (damage > 0)
//            health -= (int)damage;
//    }

//    public void TakeDamage(BombController bomb)
//    {
//        TakeDamage(bomb.damage);
//    }

//    public void GiveHealth(int amount)
//    {
//        if (amount > 0)
//            health += amount;
//    }

//    override public string ToString()
//    {
//        return health.ToString();
//    }
//}
