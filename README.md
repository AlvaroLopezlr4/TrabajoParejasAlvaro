# **Detección de movimiento con el acelerómetro en .NET MAUI**

Desarrollo de interfaces · Unidad 2 · Interfaz Natural de Usuario
![alt text](image.jpeg)
Autor: Álvaro López Repullo

## **1\. ¿Qué es una interfaz natural de usuario (NUI)?**

Una interfaz natural de usuario permite interactuar con una aplicación de la forma en que lo hacemos en la vida real: con la voz, con gestos o con el movimiento del propio dispositivo, sin depender solo del teclado, el ratón o los botones. En este trabajo usamos el **movimiento**: la aplicación "siente" cómo mueve el usuario el móvil y reacciona.

## 

## 

## **2\. ¿En qué consiste el proyecto?**

Es una aplicación móvil hecha con .NET MAUI que lee los datos del **acelerómetro** del teléfono en tiempo real. Cuando el usuario pulsa el botón de iniciar, la app:

* Muestra los valores de los ejes X, Y y Z del acelerómetro.  
* Calcula la **magnitud** del movimiento y la muestra.  
* Cambia el color de un círculo y un mensaje según la intensidad: movimiento suave, moderado o brusco.  
* **Detecta agitaciones** del dispositivo y cuenta cuántas se han producido.

La aplicación usa una única página XAML (MainPage) con su code-behind.

## 

## **3\. API utilizada**

Se usa la API de sensores de .NET MAUI, en el espacio de nombres Microsoft.Maui.Devices.Sensors, concretamente la clase **Accelerometer**:

| Elemento | Para qué sirve |
| ----- | ----- |
| Accelerometer.Default.IsSupported | Comprueba si el dispositivo tiene acelerómetro |
| Accelerometer.Default.Start(SensorSpeed.UI) | Empieza a leer el sensor con una velocidad adecuada para interfaces |
| Accelerometer.Default.Stop() | Deja de leer el sensor |
| Accelerometer.Default.ReadingChanged | Evento que se lanza cada vez que hay una lectura nueva |

Los valores se miden en unidades "g" (gravedad). Con el móvil quieto sobre una mesa, la magnitud ronda **1,0** por efecto de la gravedad.

### **Permisos y dónde se declaran**

El acelerómetro es un sensor de movimiento básico que **no requiere permisos en tiempo de ejecución** en Android ni iOS. En `Platforms/Android/AndroidManifest.xml` solo figuran `INTERNET` y `ACCESS_NETWORK_STATE` (incluidos por defecto en la plantilla de .NET MAUI), y en el código se comprueba `Accelerometer.Default.IsSupported` antes de iniciar la lectura.

## **4\. Elementos de la interfaz en XAML**

| Elemento | Nombre | Uso |
| ----- | ----- | ----- |
| ContentPage | MainPage | Página única de la aplicación |
| ScrollView \+ VerticalStackLayout | — | Colocan los controles uno debajo de otro y permiten desplazarse |
| Label | LblEstado, LblX, LblY, LblZ, LblMagnitud, LblAgitaciones | Muestran textos y datos del sensor |
| BoxView | CirculoEstado | Círculo (con esquinas redondeadas) que cambia de color según el movimiento |
| Border | — | Marco que agrupa los datos del acelerómetro |
| Button | BtnDeteccion | Inicia y detiene la detección |

## **5\. Variables y objetos del code-behind**

* **detectando** (bool): indica si la detección está activa.  
* **contadorAgitaciones** (int): número de agitaciones detectadas.  
* **ultimaAgitacion** (DateTime): momento de la última agitación, para no contar la misma varias veces seguidas.  
* **UMBRAL\_MODERADO, UMBRAL\_BRUSCO, UMBRAL\_AGITACION** (constantes): valores de magnitud que separan los niveles de movimiento.  
* **Accelerometer.Default**: objeto de la API que da acceso al sensor.  
* **magnitud** (double): raíz cuadrada de X² \+ Y² \+ Z², que resume la intensidad del movimiento en un solo número.

## **6\. Eventos y manejadores de eventos**

| Evento | Manejador | Qué hace |
| ----- | ----- | ----- |
| Clicked del botón | OnBotonDeteccionClicked | Inicia o detiene la detección según el estado actual |
| ReadingChanged del acelerómetro | Accelerometer\_ReadingChanged | Recibe cada lectura, calcula la magnitud y pide actualizar la pantalla |
| OnDisappearing de la página | OnDisappearing | Detiene el sensor si el usuario sale de la página, para ahorrar batería |

Importante: el evento ReadingChanged se produce en un hilo distinto al de la interfaz, así que para cambiar los controles se usa **MainThread.BeginInvokeOnMainThread**.

## **7\. Funcionamiento paso a paso**

1. El usuario pulsa **Iniciar detección**.  
2. La app comprueba que el móvil tiene acelerómetro y se suscribe al evento ReadingChanged.  
3. Con cada lectura se calcula la magnitud.  
4. Según la magnitud se elige el nivel (suave, moderado o brusco) y se cambia el color del círculo y el mensaje.  
5. Si la magnitud supera el umbral de agitación, se suma una agitación al contador.  
6. El usuario pulsa **Detener detección** y la app deja de leer el sensor.

## 

## **8\. Pruebas realizadas**

* Móvil quieto: magnitud cercana a 1,0 y movimiento suave.  
* Movimiento normal con la mano: movimiento moderado.  
* Sacudida fuerte: movimiento brusco y aumento del contador de agitaciones.

Se ha probado en un dispositivo físico, ya que el emulador no reproduce bien los sensores de movimiento.

## **9\. Conclusiones**

Con muy poco código, la API de sensores de .NET MAUI permite crear una interacción natural: el usuario controla la aplicación simplemente moviendo el dispositivo. Esta idea se puede ampliar a juegos, deporte, accesibilidad o aplicaciones que respondan a caídas o golpes.

