import {Injectable} from '@angular/core';
import {environment} from '../../environments/environment';
import {HttpClient} from '@angular/common/http';
import {Observable} from 'rxjs';
import {ClienteComponent} from '../cliente/cliente.component';
import {Cliente} from '../cliente/Interface/Cliente';

@Injectable({
  providedIn: 'root'
})
export class ClienteService{
  private readonly apiUrl = environment.apiBase + 'clientes/'

  constructor(private readonly httpClient: HttpClient) {
  }

  listarClientes(): Observable<Array<ClienteComponent>>{
    return this.httpClient.get<Array<ClienteComponent>>(this.apiUrl);
  }

  editar(idCliente: number, cliente: Cliente): Observable<number>{
    return this.httpClient.put<number>(this.apiUrl+idCliente, cliente);
  }

  inserir(cliente: Cliente): Observable<any>{
    return this.httpClient.post<any>(this.apiUrl, cliente);
  }

  excluir(id: number):Observable<any>{
    return this.httpClient.delete<any>(this.apiUrl+id);
  }

}
