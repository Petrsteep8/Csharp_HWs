using System;

namespace Task2_ObjectPool
{
    public interface IPoolable
    {
        bool IsActive { get; }
        void Activate();
        void Deactivate();
        void Reset();
    }

    public class ObjectPool<T> where T : class, IPoolable, new()
    {
        private readonly T[] _objects;
        private readonly int _poolSize;

        public ObjectPool(int size)
        {
            if (size < 1)
                throw new ArgumentException("Размер пула должен быть не меньше 1.", nameof(size));

            _poolSize = size;
            _objects = new T[_poolSize];

            for (int i = 0; i < _poolSize; i++)
            {
                _objects[i] = new T();
                _objects[i].Deactivate();
            }
        }

        public int ActiveCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _poolSize; i++)
                {
                    if (_objects[i].IsActive)
                        count++;
                }
                return count;
            }
        }

        public int AvailableCount => _poolSize - ActiveCount;

        public T? Get()
        {
            for (int i = 0; i < _poolSize; i++)
            {
                if (!_objects[i].IsActive)
                {
                    _objects[i].Reset();
                    _objects[i].Activate();
                    return _objects[i];
                }
            }
            return null;
        }

        public void Return(T obj)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            bool belongsToPool = false;
            for (int i = 0; i < _poolSize; i++)
            {
                if (ReferenceEquals(_objects[i], obj))
                {
                    belongsToPool = true;
                    break;
                }
            }

            if (!belongsToPool)
                throw new ArgumentException("Переданный объект не принадлежит данному пулу.", nameof(obj));

            obj.Deactivate();
        }

        public void ReturnAll()
        {
            for (int i = 0; i < _poolSize; i++)
            {
                _objects[i].Deactivate();
            }
        }
    }

    public class Bullet : IPoolable
    {
        public bool IsActive { get; private set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Damage { get; set; }

        public void Activate() => IsActive = true;

        public void Deactivate() => IsActive = false;

        public void Reset()
        {
            X = 0;
            Y = 0;
            Damage = 0;
        }

        public void Setup(float x, float y, float damage)
        {
            X = x;
            Y = y;
            Damage = damage;
        }

        public override string ToString()
        {
            return $"Bullet({X}, {Y}) dmg={Damage} [active={IsActive}]";
        }
    }

    public class ParticleEffect : IPoolable
    {
        public bool IsActive { get; private set; }
        public string EffectName { get; set; } = "";
        public float Duration { get; set; }
        public float TimeAlive { get; set; }

        public void Activate() => IsActive = true;

        public void Deactivate() => IsActive = false;

        public void Reset()
        {
            EffectName = "";
            Duration = 0;
            TimeAlive = 0;
        }

        public void Setup(string name, float duration)
        {
            EffectName = name;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"Particle '{EffectName}' dur={Duration} alive={TimeAlive} [active={IsActive}]";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            ObjectPool<Bullet> bulletPool = new ObjectPool<Bullet>(3);
            Console.WriteLine(bulletPool.AvailableCount);
            Console.WriteLine(bulletPool.ActiveCount);

            Bullet? b1 = bulletPool.Get();
            b1?.Setup(10, 20, 25);
            Console.WriteLine(b1);
            Console.WriteLine(bulletPool.AvailableCount);

            Bullet? b2 = bulletPool.Get();
            b2?.Setup(30, 40, 15);
            Bullet? b3 = bulletPool.Get();
            b3?.Setup(50, 60, 30);
            Console.WriteLine(bulletPool.AvailableCount);
            Bullet? b4 = bulletPool.Get();
            Console.WriteLine(b4 == null);
            if (b1 != null)
            {
                bulletPool.Return(b1);
                Console.WriteLine(bulletPool.AvailableCount);
                Console.WriteLine(b1.IsActive);
            }
            Bullet? reused = bulletPool.Get();
            Console.WriteLine(reused?.Damage);
            reused?.Setup(70, 80, 50);
            Console.WriteLine(reused);
            bulletPool.ReturnAll();
            Console.WriteLine(bulletPool.AvailableCount); // 3
            ObjectPool<ParticleEffect> particles = new ObjectPool<ParticleEffect>(5);
            ParticleEffect? p = particles.Get();
            p?.Setup("Explosion", 2.5f);
            Console.WriteLine(p);
        }
    }
}
