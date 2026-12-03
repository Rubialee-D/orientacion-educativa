function ListadoPases() {
    const self = this;
    const hidNumControl = document.getElementById("hidNumControl");

    this.registros = ko.observableArray();

    this.cargarPases = async () => {
        const resp = await fetch("http://localhost:5000/pases-salida/" + hidNumControl.value);
        if(resp.ok){
            const data = await resp.json();
            self.registros(data);
        }
    };

    this.eliminar = async (registro) => {
        if(confirm("¿Desea eliminar el pase de salida con flecha " + registro.Fecha + "?")){
            const resp = await fetch("http://localhost:5000/pases-salida/" + registro.IdRegistro, {
                "method": "DELETE"
            });

            if(resp.ok){
                self.cargarPases();
            }
        }
    };
}