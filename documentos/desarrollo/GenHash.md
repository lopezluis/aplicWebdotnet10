# GenHash

~~~bash
cd /home/llopez/Projects/aplicWebdotnet10/
dotnet new console -n GenHash -f net10.0
cd GenHash
dotnet add package Microsoft.Extensions.Identity.Core
~~~

Compilar un ejecutable:

~~~bash
dotnet publish -c Release -r linux-x64 --self-contained false
~~~

Invocar. Comillas simples en Bash: Si la contraseña contiene símbolos como $, ! o &, pasala entre comillas simples ('Mi$Clave!') para que Bash no intente expandir variables ni historial:

~~~bash
/home/llopez/Projects/aplicWebdotnet10/GenHash/bin/Release/net10.0/linux-x64/publish/GenHash 'caja@luislopez.com.ar' '¡Cobrador01!'
~~~

Responde:

~~~text
AQAAAAIAAYagAAAAEJNBfmN2jV+B3TEkeRftLwdhVxee/z87oHcKQhRXJ1CyLm+1bmSOoyNtHdiU12Z99A==
~~~
