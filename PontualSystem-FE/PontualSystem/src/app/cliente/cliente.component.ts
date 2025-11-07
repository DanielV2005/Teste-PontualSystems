import {Component, inject, OnInit} from '@angular/core';
import {ClienteService} from '../services/cliente.service';
import {MatTableModule} from '@angular/material/table';
import {MatIconModule} from '@angular/material/icon';
import Swal from 'sweetalert2';
import {MatDialog} from '@angular/material/dialog';
import {Dialog} from './dialog/dialog';

@Component({
  selector: 'cliente-component',
  imports: [MatTableModule, MatIconModule],
  templateUrl: './cliente.component.html',
  styleUrl: './cliente.component.css',
  standalone: true
})
export class ClienteComponent implements OnInit {

  clientes: Array<ClienteComponent> = []
  columnsToDisplay = ['id', 'nomefantasia', 'razaoSocial', 'cnpj', 'email', 'telefone', 'dataCadastro', 'acoes'];

  constructor(
    private dialogRef: MatDialog,
    private clienteService: ClienteService) {
  }

  ngOnInit(): void {
    this.carregarPagina();
  }

  carregarPagina(){
    this.clienteService.listarClientes().subscribe(data => {
      this.clientes = data;
    })
  }

  abrirDialogo(linha:any = null): void {
    console.log(linha)
    let dialogo = this.dialogRef.open(Dialog, {
      data: linha,
      height: '480px',
      width: '700px',
    });
    dialogo.afterClosed().subscribe(result => {
      this.carregarPagina();
    })
  }

  inserir(){
    this.abrirDialogo();
  }

  editar(linha: any) {
    this.abrirDialogo(linha)
  }

  excluir(linha: any) {
    this.clienteService.excluir(linha.id).subscribe(data => {
      Swal.fire({
        title: "Excluido",
        text: "Você excluiu com sucesso",
        icon: "success"
      });
      this.carregarPagina();
    })
  }
}
