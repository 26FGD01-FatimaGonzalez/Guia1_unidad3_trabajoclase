Algoritmo Lecc16_Act16
	Definir indice, cantidadMayores Como Entero
	cantidadMayores=0
	Escribir Sin Saltar"==========DATOS ACADEMICOS=========="
	Escribir "Nombre: Fatima Lourdes González Dávila"
	Escribir "Grado y Seccion: IVC"
	Escribir "Clave: 14"
	Escribir "==============================================="
	Dimension edadPersonas[7]
	Para indice = 1 Hasta 7 Hacer
		Escribir "Ingrese la edad de la edad ", indice, ": "
		Leer edadPersonas[indice]
		Si edadPersonas[indice]>=18 Entonces
			cantidadMayores=cantidadMayores+1
		Fin Si
	Fin Para
	Escribir "Cantidad de personas mayores de edad: ", cantidadMayores	
FinAlgoritmo