import {Component, inject, model, OnInit} from '@angular/core';
import {MAT_DIALOG_DATA, MatDialogModule, MatDialogRef} from '@angular/material/dialog';
import {MatButtonModule} from '@angular/material/button';
import {MatInputModule} from '@angular/material/input';
import {MatFormFieldModule} from '@angular/material/form-field';
import {FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators} from '@angular/forms';
import {Cliente} from '../Interface/Cliente';
import {NgIf} from '@angular/common';
import {ClienteService} from '../../services/cliente.service';
import { NgxMaskDirective, provideNgxMask } from 'ngx-mask';


@Component({
  selector: 'app-dialog',
  imports: [MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    FormsModule,
    ReactiveFormsModule,
    NgIf,
    NgxMaskDirective,
  ],
  templateUrl: './dialog.html',
  styleUrl: './dialog.css',
  standalone: true,
  providers: [provideNgxMask()],

})
export class Dialog implements OnInit {
  form: FormGroup;
  editar: boolean = false;

  readonly dialogRef = inject(MatDialogRef<Dialog>);
  readonly cliente = inject<Cliente>(MAT_DIALOG_DATA);

  constructor(
    private clienteService: ClienteService,
    private formBuilder: FormBuilder) {
    this.form = this.formBuilder.group({});
  }

  ngOnInit(): void {
    if (this.cliente == null)
    {
      this.editar=true;
    }
      this.form = this.formBuilder.group({
        id: [this.cliente?.id ?? 0, Validators.required],
        nomefantasia: [this.cliente?.nomeFantasia ?? '', Validators.required],
        razaoSocial: [this.cliente?.razaoSocial ?? '', Validators.required],
        cnpj: [this.cliente?.cnpj ?? '', [Validators.required, Validators.minLength(14), Validators.maxLength(14)]],
        email: [this.cliente?.email ?? '', [Validators.required, Validators.email]],
        telefone: [this.cliente?.telefone ?? '', [Validators.required, Validators.pattern(/^\d+$/)]],
        dataCadastro: [
          this.formatarData(this.cliente?.dataCadastro) ?? null, // Format the date here
        ],
      });
  }

  onSave(){
    if (this.form.valid) {
      const cliente = {
        ...this.form.value,
      };
      if(!this.editar)
      {
        this.clienteService.editar(this.cliente?.id ?? 0, cliente).subscribe(data => {
          this.dialogRef.close(cliente);
        })
      }
      else
      {
        this.clienteService.inserir(cliente).subscribe(data => {
          this.dialogRef.close(cliente);
        })
      }

    }
  }

  private formatarData(datetime: string | null | undefined): string | null {
    if (!datetime) {
      return null;
    }
    return datetime.split('T')[0];
  }
}
