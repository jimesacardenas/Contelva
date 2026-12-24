import { LocalizationPipe } from '@abp/ng.core';
import { CurrencyPipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';
import { EstimateDto, Model130Exemption } from '../../proxy/taxes';

interface TicketLine {
  name: string;
  amount: number;
  box?: string;
}

const EXEMPTIONS: Record<Model130Exemption, string> = {
  [Model130Exemption.ByWithholdings]: '::Profile:Model130:ExemptByWithholdings',
  [Model130Exemption.ByRefund]: '::Profile:Model130:ExemptByRefund',
  [Model130Exemption.ActivityNotStarted]: '::Estimate:ActivityNotStarted',
};

/** The boxes of a model and the amount to set aside, or why the model does not have to be filed. */
@Component({
  selector: 'app-estimate-ticket',
  templateUrl: './estimate-ticket.component.html',
  styleUrl: './estimate-ticket.component.scss',
  imports: [CurrencyPipe, LocalizationPipe],
})
export class EstimateTicketComponent {
  readonly estimate = input.required<EstimateDto>();

  protected readonly exemption = computed(() => {
    const model = this.estimate().model130;
    return model && !model.required ? EXEMPTIONS[model.reason!] : null;
  });

  protected readonly toSetAside = computed(() => {
    const { model303, model130 } = this.estimate();
    return model303 ? model303.toSetAside : model130!.payment;
  });

  protected readonly lines = computed<TicketLine[]>(() => {
    const { model303, model130 } = this.estimate();
    if (model303) {
      return [
        { name: '::Estimate:VatCharged', amount: model303.vatCharged! },
        { name: '::Estimate:VatDeductible', amount: model303.vatDeductible! },
        { name: '::Estimate:CreditApplied', amount: model303.creditApplied! },
        { name: '::Estimate:Result', amount: model303.result! },
      ];
    }
    const boxes = model130!.boxes!;
    return [
      { box: '03', amount: boxes.box03! },
      { box: '04', amount: boxes.box04! },
      { box: '05', amount: boxes.box05! },
      { box: '06', amount: boxes.box06! },
      { box: '07', amount: boxes.box07! },
      { box: '13', amount: boxes.box13! },
      { box: '14', amount: boxes.box14! },
      { box: '15', amount: boxes.box15! },
      { box: '19', amount: boxes.box19! },
    ].map(x => ({ ...x, name: `::Estimate:Box${x.box}` }));
  });
}
