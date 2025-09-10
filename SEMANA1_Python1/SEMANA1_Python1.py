from ast import Num


def ejer1():
    Nombre = input("Ingrese su nombre: ")
    Carrera = input("Ingrese su carrera: ")

    print(f"\n{Nombre}, bienvenido a Fundamentos de Algoritmo de la {Carrera}")

def ejer2():
    print("\"Brandon\"")
def ejer3():
    num1 = int(input("Ingrese numero 1: "))
    num2 = int(input("Ingrese numero 2: "))

    print("Suma: ", (num1+num2))
    print("Resta: ", (num1 - num2))
    print("Multiplicacion: ", (num1*num2))
    print("Division: ", (num1/num2))

    import math #Importando liberia Math

def ejer4():
    num = float(input("Ingrese un numero decimal: "));

    raiz2 = math.sqrt(num)
    redo = round (num,0)
    cubo = math.pow(num,3)
    raiz3 = math.pow(num,1/3)

    print("\nRaiz 2: ". raiz2)
    print("Redondeado: ", redo)
    print("Al cubo: ", cubo)
    print("Raiz 3: ", raiz3)
def ejer5():
    num = input ("Ingrese un numero: ")

    entero = int (num)
    deci = float (num)

    print("\nResto: ", entero%2)
    print("Dividido 3: ", deci/3)

ejer4()
