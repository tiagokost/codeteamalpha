package br.com.codeteam.codeteamapiwebadmin.controller;


import br.com.codeteam.codeteamapiwebadmin.model.Dashboard;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("/dashboard")
public class DashboardController {

    @GetMapping( produces = "application/json")
    public List<Dashboard> get() {
        return null;
    }
}
