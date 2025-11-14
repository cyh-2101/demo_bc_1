using UnityEngine;
using System.Collections.Generic;

public class AnimalManager : MonoBehaviour
{
    //FEATURE 1: PROPERTIES
    //Property to control food amount (keeps it between 0-100)
    private float food;
    public float Food
    {
        get { return food; }
        set 
        { 
            if (value < 0) food = 0;
            else if (value > 100) food = 100;
            else food = value;
        }
    }

    //FEATURE 2: ATTRIBUTES
    //shows in Unity Inspector
    [SerializeField]
    private bool showLogs = true;

    //FEATURE 3: GENERICS
    //stores animals
    private List<Animal> animals = new List<Animal>();

    private float timer = 0f;

    void Start()
    {
        //Create animals
        animals.Add(new Cat("qq"));
        animals.Add(new Dog("hh"));
        
        Food = 50f;
        
        Debug.Log("=== Started ===");
        Debug.Log("Press SPACE to feed animals");
    }

    void Update()
    {
        //Food grows over time
        Food = Food + Time.deltaTime * 5f;

        timer = timer + Time.deltaTime;

        //Animals make sounds every 3 seconds
        if (timer >= 3f)
        {
            timer = 0f;
            
            foreach (Animal animal in animals)
            {
                string sound = animal.MakeSound();
                if (showLogs)
                {
                    Debug.Log(animal.Name + ": " + sound);
                }
            }
        }

        // Press Space to feed
        if (Input.GetKeyDown(KeyCode.Space))
        {
            foreach (Animal animal in animals)
            {
                if (Food >= 10f)
                {
                    Food = Food - 10f;
                    animal.Energy = animal.Energy + 10f;
                    Debug.Log("Fed " + animal.Name + ". Food left: " + Food);
                }
            }
        }
    }
}

//Animal class
public class Animal
{
    public string Name;
    public float Energy;

    public Animal(string name)
    {
        Name = name;
        Energy = 50f;
    }

    public virtual string MakeSound()
    {
        return "...";
    }
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }

    public override string MakeSound()
    {
        return "Meow!";
    }
}

public class Dog : Animal
{
    public Dog(string name) : base(name) { }

    public override string MakeSound()
    {
        return "Woof!";
    }
}