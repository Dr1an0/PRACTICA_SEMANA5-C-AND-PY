import math

nota = int(input("Ingrese una nota (0-20): "))

if nota < 0 or nota > 20:
    print("Error: la nota debe estar entre 0 y 20.")
else:
    if 0 <= nota <= 10:
        clasificacion = "Desaprobado"
    elif 11 <= nota <= 13:
        clasificacion = "Regular"
    elif 14 <= nota <= 17:
        clasificacion = "Bueno"
    else:
        clasificacion = "Excelente"
    
    print("Clasificación:", clasificacion)

    if nota >= 14 and nota % 2 == 0:
        print("Buen desempeño con nota par.")
    elif nota % 2 != 0 or nota <= 11:
        print("Necesita reforzar.")

    raiz = math.sqrt(nota)
    cubo = nota ** 3

    print("Raíz cuadrada:", format(raiz, ".1f"))
    print("Cubo de la nota:", cubo)
