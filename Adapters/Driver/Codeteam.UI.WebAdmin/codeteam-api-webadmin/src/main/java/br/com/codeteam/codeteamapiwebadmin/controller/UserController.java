package br.com.codeteam.codeteamapiwebadmin.controller;

import br.com.codeteam.codeteamapiwebadmin.model.User;
import br.com.codeteam.codeteamapiwebadmin.model.UserResource;
import br.com.codeteam.codeteamapiwebadmin.payload.UserResourceResponse;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

@RestController
@RequestMapping("/user")
public class UserController {

    @GetMapping( name = "get-user-resource")
    public UserResourceResponse getUserResource(){
        UserResourceResponse response = new UserResourceResponse();

        List<UserResource> resources = new ArrayList<>();
        resources.add(
                UserResource.builder()
                        .label("Home")
                        .name("HOME")
                        .route("/")
                        .icon("home")
                        .build());
        resources.add(
                UserResource.builder()
                        .label("Plataforma")
                        .name("TENANT")
                        .route("/tenant")
                        .icon("tenant")
                        .build());
        resources.add(
                UserResource.builder()
                        .label("Cliente Corporativo")
                        .name("CORP_CUSTOMER")
                        .route("/corp-customer")
                        .icon("corpCustomer")
                        .build());
        resources.add(
                UserResource.builder()
                        .label("Estabelecimento")
                        .name("BUSINESS")
                        .route("/business")
                        .icon("business")
                        .build());

        resources.add(
                UserResource.builder()
                        .label("Catalogo de Ofertas")
                        .name("OFFER_CATALOG")
                        .route("/offer-catalog")
                        .icon("offerCatalog")
                        .build());
        resources.add(
                UserResource.builder()
                        .label("Controle Acesso")
                        .name("CA")
                        .route("/ca")
                        .icon("accountBox")
                        .build());


        resources.add(
                UserResource.builder()
                        .label("Ajuda")
                        .name("HELP")
                        .route("/help")
                        .icon("help")
                        .build());

       /* resources.add(
                UserResource.builder()
                .label("Anunciante")
                .name("ANUNCIANTE")
                .route("/anunciante")
                .build());

        resources.add(
                UserResource.builder()
                .label("Plataforma")
                .name("PLATAFORMA")
                .route("/platform")
                        .icon("workOutline")
                .build());

        resources.add(
                UserResource.builder()
                .label("Estabelecimento")
                .name("ESTABELECIMENTO")
                .route("/estabelecimento")
                        .icon("mail")
                .build());

        resources.add(
                UserResource.builder()
                .label("Cliente Corporativo")
                .name("CLIENTE_CORPORATIVO")
                .route("/corporate-client")
                        .icon("keybouardDoubleArrow")
                .build());

        resources.add(
                UserResource.builder()
                        .label("Ajuda")
                        .name("HELP")
                        .route("/help")
                        .icon("mail")
                        .build());

        */

        response.setResources(resources);
        return response;
    }
}
